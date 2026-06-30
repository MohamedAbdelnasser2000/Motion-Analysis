using System.Text.Json;
using OpenCvSharp;
using SportMotionAnalysis.Core.Models;
using Serilog;

namespace SportMotionAnalysis.Core.Services;

/// <summary>
/// خدمة معالجة تشوهات العدسة (Lens Distortion Correction - Undistortion).
/// </summary>
public class LensDistortionService
{
    /// <summary>
    /// يصحح تشوه العدسة في الصورة بناءً على معاملات المعايرة
    /// </summary>
    /// <param name="frame">الصورة الأصلية (المشوهة)</param>
    /// <param name="calibration">بيانات المعايرة المحتوية على معاملات التشوه والمصفوفة</param>
    /// <returns>الصورة المصححة، أو نفس الصورة إذا فشل التصحيح</returns>
    public Mat UndistortFrame(Mat frame, Calibration calibration)
    {
        if (!calibration.HasLensDistortion || 
            string.IsNullOrEmpty(calibration.CameraMatrixJson) || 
            string.IsNullOrEmpty(calibration.LensDistortionCoeffs))
        {
            return frame; // لا يوجد تشوه مسجل
        }

        try
        {
            // استخراج مصفوفة الكاميرا 3x3
            var cameraMatrixData = JsonSerializer.Deserialize<double[][]>(calibration.CameraMatrixJson);
            if (cameraMatrixData == null || cameraMatrixData.Length != 3) return frame;

            using var cameraMatrix = new Mat(3, 3, MatType.CV_64F);
            for (int r = 0; r < 3; r++)
                for (int c = 0; c < 3; c++)
                    cameraMatrix.Set(r, c, cameraMatrixData[r][c]);

            // استخراج معاملات التشوه (k1, k2, p1, p2, k3)
            var distDict = JsonSerializer.Deserialize<Dictionary<string, double>>(calibration.LensDistortionCoeffs);
            if (distDict == null) return frame;

            using var distCoeffs = new Mat(1, 5, MatType.CV_64F);
            distCoeffs.Set(0, 0, distDict.GetValueOrDefault("k1", 0));
            distCoeffs.Set(0, 1, distDict.GetValueOrDefault("k2", 0));
            distCoeffs.Set(0, 2, distDict.GetValueOrDefault("p1", 0));
            distCoeffs.Set(0, 3, distDict.GetValueOrDefault("p2", 0));
            distCoeffs.Set(0, 4, distDict.GetValueOrDefault("k3", 0));

            // إنشاء مصفوفة كاميرا جديدة محسنة لتقليل الحواف السوداء (اختياري)
            using var newCameraMatrix = Cv2.GetOptimalNewCameraMatrix(
                cameraMatrix, distCoeffs, frame.Size(), 1, frame.Size(), out var validPixROI);

            // تصحيح التشوه
            var undistorted = new Mat();
            Cv2.Undistort(frame, undistorted, cameraMatrix, distCoeffs, newCameraMatrix);

            return undistorted;
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "فشل تصحيح تشوه العدسة، سيتم إرجاع الإطار الأصلي.");
            return frame;
        }
    }

    /// <summary>
    /// يصحح إحداثيات نقطة ثنائية الأبعاد بدون معالجة الصورة كاملة (أسرع للتحليل الرياضي المباشر).
    /// </summary>
    public (float x, float y) UndistortPoint(float x, float y, Calibration calibration)
    {
        if (!calibration.HasLensDistortion || 
            string.IsNullOrEmpty(calibration.CameraMatrixJson) || 
            string.IsNullOrEmpty(calibration.LensDistortionCoeffs))
        {
            return (x, y);
        }

        try
        {
            var cameraMatrixData = JsonSerializer.Deserialize<double[][]>(calibration.CameraMatrixJson);
            var distDict = JsonSerializer.Deserialize<Dictionary<string, double>>(calibration.LensDistortionCoeffs);
            if (cameraMatrixData == null || distDict == null) return (x, y);

            using var cameraMatrix = new Mat(3, 3, MatType.CV_64F);
            for (int r = 0; r < 3; r++)
                for (int c = 0; c < 3; c++)
                    cameraMatrix.Set(r, c, cameraMatrixData[r][c]);

            using var distCoeffs = new Mat(1, 5, MatType.CV_64F);
            distCoeffs.Set(0, 0, distDict.GetValueOrDefault("k1", 0));
            distCoeffs.Set(0, 1, distDict.GetValueOrDefault("k2", 0));
            distCoeffs.Set(0, 2, distDict.GetValueOrDefault("p1", 0));
            distCoeffs.Set(0, 3, distDict.GetValueOrDefault("p2", 0));
            distCoeffs.Set(0, 4, distDict.GetValueOrDefault("k3", 0));

            // نقطة واحدة للإدخال
            var srcPoints = new[] { new Point2f(x, y) };
            
            // تصحيح إحداثيات النقطة فقط
            using var srcMat = Mat.FromArray(srcPoints);
            using var dstMat = new Mat();
            Cv2.UndistortPoints(srcMat, dstMat, cameraMatrix, distCoeffs);

            var pt = dstMat.Get<Point2f>(0, 0);

            // UndistortPoints تُرجع نقاطاً مقيسة (Normalized). 
            // يجب إعادة ضربها في مصفوفة الكاميرا للحصول على البكسلات المصححة
            double fx = cameraMatrixData[0][0];
            double fy = cameraMatrixData[1][1];
            double cx = cameraMatrixData[0][2];
            double cy = cameraMatrixData[1][2];

            float correctedX = (float)(pt.X * fx + cx);
            float correctedY = (float)(pt.Y * fy + cy);

            return (correctedX, correctedY);
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "فشل تصحيح إحداثيات النقطة، سيتم إرجاع الإحداثيات الأصلية.");
            return (x, y);
        }
    }
}
