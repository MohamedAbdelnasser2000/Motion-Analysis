using System.Numerics;
using SportMotionAnalysis.Core.Enums;
using SportMotionAnalysis.Core.Interfaces;

namespace SportMotionAnalysis.Core.Services;

/// <summary>
/// خدمة تحليل ورسم مسار الحركة (Trajectory) لنقاط معينة عبر الزمن.
/// مفيد لتتبع مسار البار (Barbell Path) أو مسار مركز الكتلة.
/// </summary>
public class TrajectoryService
{
    private readonly Dictionary<JointName, List<Vector2>> _trajectories = new();
    private readonly int _maxHistory = 150; // الاحتفاظ بآخر 150 إطار فقط لكل نقطة (حوالي 5 ثوانٍ)

    /// <summary>
    /// إضافة نقاط الهيكل للإطار الحالي إلى المسار
    /// </summary>
    public void AddFrame(List<PoseLandmark> landmarks)
    {
        if (landmarks == null || landmarks.Count == 0) return;

        // مفاصل رئيسية نهتم بمسارها (مثل اليدين والقدمين)
        var trackedJoints = new[] 
        { 
            JointName.ElbowLeft, JointName.ElbowRight, 
            JointName.AnkleLeft, JointName.AnkleRight 
        };

        foreach (var joint in trackedJoints)
        {
            var lm = landmarks.FirstOrDefault(l => l.Index == (int)joint);
            if (lm != null && lm.Visibility > 0.5f)
            {
                if (!_trajectories.ContainsKey(joint))
                    _trajectories[joint] = new List<Vector2>();

                var list = _trajectories[joint];
                list.Add(new Vector2(lm.X, lm.Y));

                if (list.Count > _maxHistory)
                {
                    list.RemoveAt(0); // إزالة الأقدم
                }
            }
        }
    }

    /// <summary>
    /// استرجاع المسار التاريخي لمفصل معين
    /// </summary>
    public IReadOnlyList<Vector2> GetTrajectory(JointName joint)
    {
        if (_trajectories.TryGetValue(joint, out var path))
        {
            return path.AsReadOnly();
        }
        return Array.Empty<Vector2>();
    }

    /// <summary>
    /// مسح كل المسارات (عند بدء جلسة جديدة مثلاً)
    /// </summary>
    public void Clear()
    {
        _trajectories.Clear();
    }
}
