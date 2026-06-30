using SportMotionAnalysis.Core.Enums;
using SportMotionAnalysis.Core.Interfaces;

namespace SportMotionAnalysis.Core.Services;

public class AngleCalculator : IAngleCalculator
{
    public float CalculateAngle(PoseLandmark a, PoseLandmark b, PoseLandmark c)
    {
        return CalculateAngle2D(a.X, a.Y, b.X, b.Y, c.X, c.Y);
    }

    public Dictionary<JointName, float> CalculateAllAngles(IList<PoseLandmark> landmarks)
    {
        var result = new Dictionary<JointName, float>();
        if (landmarks == null || landmarks.Count < 33) return result;
        
        result[JointName.ElbowLeft] = CalculateAngle(landmarks[11], landmarks[13], landmarks[15]);
        result[JointName.ElbowRight] = CalculateAngle(landmarks[12], landmarks[14], landmarks[16]);
        result[JointName.ShoulderLeft] = CalculateAngle(landmarks[23], landmarks[11], landmarks[13]);
        result[JointName.ShoulderRight] = CalculateAngle(landmarks[24], landmarks[12], landmarks[14]);
        result[JointName.HipLeft] = CalculateAngle(landmarks[11], landmarks[23], landmarks[25]);
        result[JointName.HipRight] = CalculateAngle(landmarks[12], landmarks[24], landmarks[26]);
        result[JointName.KneeLeft] = CalculateAngle(landmarks[23], landmarks[25], landmarks[27]);
        result[JointName.KneeRight] = CalculateAngle(landmarks[24], landmarks[26], landmarks[28]);
        result[JointName.AnkleLeft] = CalculateAngle(landmarks[25], landmarks[27], landmarks[31]);
        result[JointName.AnkleRight] = CalculateAngle(landmarks[26], landmarks[28], landmarks[32]);

        return result;
    }

    public float CalculateAngle2D(float ax, float ay, float bx, float by, float cx, float cy)
    {
        // حساب المتجهات
        float bax = ax - bx;
        float bay = ay - by;
        float bcx = cx - bx;
        float bcy = cy - by;

        float dotProduct = (bax * bcx) + (bay * bcy);
        float magnitudeBA = (float)Math.Sqrt((bax * bax) + (bay * bay));
        float magnitudeBC = (float)Math.Sqrt((bcx * bcx) + (bcy * bcy));

        if (magnitudeBA == 0 || magnitudeBC == 0) return 0f;

        float cosineAngle = dotProduct / (magnitudeBA * magnitudeBC);
        cosineAngle = Math.Max(-1f, Math.Min(1f, cosineAngle));

        float angleInRadians = (float)Math.Acos(cosineAngle);
        float angleInDegrees = angleInRadians * (180f / (float)Math.PI);

        return (float)Math.Round(angleInDegrees, 1);
    }
}
