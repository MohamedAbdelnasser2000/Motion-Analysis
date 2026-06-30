using System.Numerics;
using SportMotionAnalysis.Core.Interfaces;

namespace SportMotionAnalysis.Core.Services;

/// <summary>
/// خدمة لحساب السرعة والتسارع (Kinematics) ومركز الكتلة (Center of Mass)
/// </summary>
public class KinematicsCalculator
{
    /// <summary>
    /// حساب السرعة الزاوية (درجة / ثانية)
    /// </summary>
    public float CalculateVelocity(float previousAngle, float currentAngle, double previousTime, double currentTime)
    {
        double dt = currentTime - previousTime;
        if (dt <= 0) return 0f;

        return (float)((currentAngle - previousAngle) / dt);
    }

    /// <summary>
    /// حساب التسارع الزاوي (درجة / ثانية²)
    /// </summary>
    public float CalculateAcceleration(float previousVelocity, float currentVelocity, double previousTime, double currentTime)
    {
        double dt = currentTime - previousTime;
        if (dt <= 0) return 0f;

        return (float)((currentVelocity - previousVelocity) / dt);
    }

    /// <summary>
    /// حساب السرعة الخطية بين نقطتين (بكسل/ثانية أو سم/ثانية بناءً على المعايرة)
    /// </summary>
    public float CalculateLinearVelocity(Vector2 prevPoint, Vector2 currentPoint, double previousTime, double currentTime)
    {
        double dt = currentTime - previousTime;
        if (dt <= 0) return 0f;

        float distance = Vector2.Distance(prevPoint, currentPoint);
        return (float)(distance / dt);
    }

    /// <summary>
    /// تقدير مركز الكتلة (Center of Mass) تقريبياً بناءً على النقاط المفصلية الرئيسية
    /// </summary>
    public Vector2? CalculateCenterOfMass(List<PoseLandmark> landmarks)
    {
        if (landmarks == null || landmarks.Count < 25) 
            return null;

        // الأوزان التقريبية لأجزاء الجسم حسب ديمبستر (Dempster's body segment parameters)
        // الجذع والرأس ~ 60%، الفخذين ~ 20%، الساقين ~ 10%، الذراعين ~ 10%
        
        try 
        {
            var leftShoulder = GetLandmarkVector(landmarks, 11);
            var rightShoulder = GetLandmarkVector(landmarks, 12);
            var leftHip = GetLandmarkVector(landmarks, 23);
            var rightHip = GetLandmarkVector(landmarks, 24);
            
            var leftKnee = GetLandmarkVector(landmarks, 25);
            var rightKnee = GetLandmarkVector(landmarks, 26);
            var leftAnkle = GetLandmarkVector(landmarks, 27);
            var rightAnkle = GetLandmarkVector(landmarks, 28);

            // نقطة الجذع (منتصف المسافة بين الكتفين والوركين)
            var trunkCoM = (leftShoulder + rightShoulder + leftHip + rightHip) / 4f;
            
            // الفخذين
            var leftThighCoM = (leftHip + leftKnee) / 2f;
            var rightThighCoM = (rightHip + rightKnee) / 2f;
            
            // الساقين
            var leftCalfCoM = (leftKnee + leftAnkle) / 2f;
            var rightCalfCoM = (rightKnee + rightAnkle) / 2f;

            // حساب مرجح
            var totalCoM = (trunkCoM * 0.60f) + 
                           (leftThighCoM * 0.10f) + (rightThighCoM * 0.10f) +
                           (leftCalfCoM * 0.05f) + (rightCalfCoM * 0.05f);
                           
            // تعويض الباقي (الذراعين والرأس) في الجذع لتبسيط النموذج
            totalCoM += trunkCoM * 0.10f; 

            return totalCoM;
        }
        catch 
        {
            return null; // إذا فشل جلب أي نقطة
        }
    }

    private Vector2 GetLandmarkVector(List<PoseLandmark> landmarks, int index)
    {
        var lm = landmarks.FirstOrDefault(l => l.Index == index);
        if (lm == null) throw new ArgumentException($"Landmark {index} not found");
        return new Vector2(lm.X, lm.Y);
    }
}
