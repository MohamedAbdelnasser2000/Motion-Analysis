using System.Collections.Generic;

namespace SportMotionAnalysis.UI.Localization;

public static class LocalizationManager
{
    public static string CurrentLanguage { get; private set; } = "AR";

    private static readonly Dictionary<string, Dictionary<string, string>> _strings = new()
    {
        {
            "AR", new Dictionary<string, string>
            {
                { "Dashboard", "لوحة القيادة" },
                { "Analysis", "تحليل الفيديو" },
                { "Athletes", "اللاعبين" },
                { "Reports", "التقارير" },
                { "Settings", "الإعدادات" },
                { "Calibration", "المعايرة" },
                { "Start", "ابدأ" },
                { "Stop", "إيقاف" },
                { "Save", "حفظ" },
                { "Cancel", "إلغاء" },
                { "Error", "خطأ" },
                { "Success", "نجاح" }
            }
        },
        {
            "EN", new Dictionary<string, string>
            {
                { "Dashboard", "Dashboard" },
                { "Analysis", "Video Analysis" },
                { "Athletes", "Athletes" },
                { "Reports", "Reports" },
                { "Settings", "Settings" },
                { "Calibration", "Calibration" },
                { "Start", "Start" },
                { "Stop", "Stop" },
                { "Save", "Save" },
                { "Cancel", "Cancel" },
                { "Error", "Error" },
                { "Success", "Success" }
            }
        }
    };

    public static void SetLanguage(string langCode)
    {
        if (_strings.ContainsKey(langCode))
        {
            CurrentLanguage = langCode;
        }
    }

    public static string GetString(string key)
    {
        if (_strings.TryGetValue(CurrentLanguage, out var langDict))
        {
            if (langDict.TryGetValue(key, out var val))
            {
                return val;
            }
        }
        return key; // Fallback to key
    }
}
