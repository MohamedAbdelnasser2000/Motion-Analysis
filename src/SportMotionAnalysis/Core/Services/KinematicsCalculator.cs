namespace SportMotionAnalysis.Core.Services;

/// <summary>
/// خدمة لحساب السرعة والتسارع (Kinematics) للحركة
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
}
