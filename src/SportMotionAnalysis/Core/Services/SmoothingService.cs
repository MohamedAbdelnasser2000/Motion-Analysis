namespace SportMotionAnalysis.Core.Services;

/// <summary>
/// خدمة تنعيم الإشارات (Smoothing) للزوايا والنقاط لإزالة الاهتزاز
/// </summary>
public class SmoothingService
{
    private readonly int _windowSize;
    private readonly Queue<float> _window;

    public SmoothingService(int windowSize = 5)
    {
        _windowSize = windowSize;
        _window = new Queue<float>(windowSize);
    }

    /// <summary>
    /// تطبيق فلتر المتوسط المتحرك (Moving Average) مع رفض القيم الشاذة (Outliers)
    /// </summary>
    public float Smooth(float newValue)
    {
        if (_window.Count >= _windowSize)
        {
            _window.Dequeue();
        }
        
        // Outlier Rejection: رفض القفزات غير المنطقية
        if (_window.Count > 0)
        {
            float mean = _window.Average();
            // إذا تغيرت الزاوية فجأة بأكثر من 40 درجة في إطار واحد، غالباً هذا خطأ من الذكاء الاصطناعي
            if (Math.Abs(newValue - mean) > 40f)
            {
                newValue = mean; // استخدم المتوسط بدلاً من القيمة الشاذة
            }
        }

        _window.Enqueue(newValue);
        return _window.Average();
    }
    
    /// <summary>
    /// إعادة ضبط الفلتر (عند بدء جلسة جديدة)
    /// </summary>
    public void Reset()
    {
        _window.Clear();
    }
}
