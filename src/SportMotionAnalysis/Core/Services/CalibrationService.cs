using OpenCvSharp;
using Serilog;
using SportMotionAnalysis.Core.Interfaces;
using SportMotionAnalysis.Core.Models;

namespace SportMotionAnalysis.Core.Services;

/// <summary>
/// خدمة معايرة الكاميرا — تدعم المعايرة الخطية والمنظورية (Perspective) الحقيقية باستخدام OpenCvSharp.
/// </summary>
public class CalibrationService : ICalibrationService
{
    // ────────────────────────────────────────────────────────
    // Linear Calibration — بسيطة وسريعة (نقطتان + مسافة حقيقية)
    // ────────────────────────────────────────────────────────
    public Calibration CalibrateLinear(
        (float x, float y) point1,
        (float x, float y) point2,
        float realDistanceCm,
        string name,
        int cameraIndex = 0)
    {
        float dx = point2.x - point1.x;
        float dy = point2.y - point1.y;
        float pixelDistance = (float)Math.Sqrt((dx * dx) + (dy * dy));

        float pixelsPerCm = pixelDistance > 0 ? pixelDistance / realDistanceCm : 1.0f;

        Log.Information("Linear calibration '{Name}': {Px} px/cm", name, pixelsPerCm);

        return new Calibration
        {
            Name          = name,
            CameraIndex   = cameraIndex,
            PixelsPerCm   = pixelsPerCm,
            CreatedAt     = DateTime.Now
        };
    }

    // ────────────────────────────────────────────────────────
    // ✅ Perspective Calibration — حقيقي باستخدام OpenCvSharp Homography
    // ────────────────────────────────────────────────────────
    /// <summary>
    /// يحسب مصفوفة Homography لتحويل إحداثيات الصورة إلى إحداثيات عالم حقيقي.
    /// يتطلب 4 نقاط على الأقل لكلٍّ من الصورة والعالم.
    /// </summary>
    public Calibration CalibratePerspective(
        (float x, float y)[] imagePoints,
        (float x, float y)[] worldPoints,
        string name,
        int cameraIndex = 0)
    {
        if (imagePoints.Length < 4 || worldPoints.Length < 4)
        {
            Log.Warning("Perspective calibration requires at least 4 point pairs. Falling back to default.");
            return new Calibration
            {
                Name        = name,
                CameraIndex = cameraIndex,
                PixelsPerCm = 1.0f,
                CreatedAt   = DateTime.Now
            };
        }

        try
        {
            // تحويل المصفوفات إلى Point2f[] لـ OpenCvSharp
            var srcPts = imagePoints.Select(p => new Point2f(p.x, p.y)).ToArray();
            var dstPts = worldPoints.Select(p => new Point2f(p.x, p.y)).ToArray();

            using var srcMat = new Mat(srcPts.Length, 1, MatType.CV_32FC2, srcPts);
            using var dstMat = new Mat(dstPts.Length, 1, MatType.CV_32FC2, dstPts);

            // حساب مصفوفة Homography
            using var H = Cv2.FindHomography(srcMat, dstMat, HomographyMethods.Ransac);

            if (H.Empty())
                throw new Exception("FindHomography returned empty matrix");

            // تحويل المصفوفة إلى JSON للحفظ في قاعدة البيانات
            var homographyJson = MatrixToJson(H);

            // تقدير PixelsPerCm من أول نقطتين
            float dx = worldPoints[1].x - worldPoints[0].x;
            float dy = worldPoints[1].y - worldPoints[0].y;
            float realDist = (float)Math.Sqrt(dx * dx + dy * dy);

            float px = imagePoints[1].x - imagePoints[0].x;
            float py = imagePoints[1].y - imagePoints[0].y;
            float pixDist = (float)Math.Sqrt(px * px + py * py);

            float pxPerCm = realDist > 0 ? pixDist / realDist : 1.0f;

            Log.Information("Perspective calibration '{Name}' computed. px/cm≈{PxCm}", name, pxPerCm);

            return new Calibration
            {
                Name             = name,
                CameraIndex      = cameraIndex,
                PixelsPerCm      = pxPerCm,
                HomographyMatrixJson = homographyJson,
                CreatedAt        = DateTime.Now
            };
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Perspective calibration failed. Returning default calibration.");
            return new Calibration
            {
                Name        = name,
                CameraIndex = cameraIndex,
                PixelsPerCm = 1.0f,
                CreatedAt   = DateTime.Now
            };
        }
    }

    // ────────────────────────────────────────────────────────
    // تحويل نقطة بالبكسل إلى سنتيمتر
    // ────────────────────────────────────────────────────────
    public (float x, float y) CorrectPoint(float px, float py, Calibration calibration)
    {
        // إذا كانت هناك مصفوفة Homography، استخدمها للتحويل الدقيق
        if (!string.IsNullOrEmpty(calibration.HomographyMatrixJson))
        {
            try
            {
                var worldPt = ApplyHomography(px, py, calibration.HomographyMatrixJson!);
                return worldPt;
            }
            catch (Exception ex)
            {
                Log.Warning(ex, "Homography transform failed; falling back to linear.");
            }
        }

        // المعايرة الخطية البسيطة
        float cmX = px / calibration.PixelsPerCm;
        float cmY = py / calibration.PixelsPerCm;
        return (cmX, cmY);
    }

    public float CalculateRealDistance(float px1, float py1, float px2, float py2, Calibration calibration)
    {
        var (cx1, cy1) = CorrectPoint(px1, py1, calibration);
        var (cx2, cy2) = CorrectPoint(px2, py2, calibration);

        double dx = cx1 - cx2;
        double dy = cy1 - cy2;
        return (float)Math.Sqrt(dx * dx + dy * dy);
    }

    public async Task<ReferenceMovement> CalibrateFromSessionAsync(int sessionId, string movementType, string notes)
    {
        // تُكمَل لاحقاً بقراءة بيانات JointAngles من قاعدة البيانات وحساب نطاق مرجعي
        await Task.Delay(100);
        return new ReferenceMovement
        {
            MovementName = movementType,
            Description  = notes,
            CreatedAt    = DateTime.UtcNow
        };
    }

    // ────────────────────────────────────────────────────────
    // Helper — تحويل Mat إلى JSON
    // ────────────────────────────────────────────────────────
    private static string MatrixToJson(Mat mat)
    {
        var rows = new List<List<double>>();
        for (int r = 0; r < mat.Rows; r++)
        {
            var row = new List<double>();
            for (int c = 0; c < mat.Cols; c++)
                row.Add(mat.At<double>(r, c));
            rows.Add(row);
        }
        return System.Text.Json.JsonSerializer.Serialize(rows);
    }

    // ────────────────────────────────────────────────────────
    // Helper — تطبيق Homography على نقطة واحدة
    // ────────────────────────────────────────────────────────
    private static (float x, float y) ApplyHomography(float px, float py, string homographyJson)
    {
        var rows = System.Text.Json.JsonSerializer.Deserialize<List<List<double>>>(homographyJson)!;

        // H * [px, py, 1]
        double wx = rows[0][0] * px + rows[0][1] * py + rows[0][2];
        double wy = rows[1][0] * px + rows[1][1] * py + rows[1][2];
        double wz = rows[2][0] * px + rows[2][1] * py + rows[2][2];

        if (Math.Abs(wz) < 1e-10) return (0, 0);
        return ((float)(wx / wz), (float)(wy / wz));
    }
}
