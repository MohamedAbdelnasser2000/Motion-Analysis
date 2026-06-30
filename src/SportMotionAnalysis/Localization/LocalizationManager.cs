using System.Globalization;
using System.Resources;

namespace SportMotionAnalysis.Localization;

/// <summary>
/// مدير اللغات — يدعم العربية (RTL) والإنجليزية (LTR)
/// يغير لغة التطبيق ديناميكياً بدون إعادة تشغيل
/// </summary>
public static class LocalizationManager
{
    private static string _currentLanguage = "ar";
    private static readonly Dictionary<string, Dictionary<string, string>> _strings = new();

    // ==================== Language Setup ====================

    public static string CurrentLanguage => _currentLanguage;
    public static bool IsRtl => _currentLanguage == "ar";

    /// <summary>تهيئة اللغة من الإعدادات</summary>
    public static void Initialize(string language = "ar")
    {
        _currentLanguage = language;
        LoadStrings();

        // تطبيق الـ Culture
        var culture = language == "ar"
            ? new CultureInfo("ar-SA")
            : new CultureInfo("en-US");

        Thread.CurrentThread.CurrentCulture   = culture;
        Thread.CurrentThread.CurrentUICulture = culture;
    }

    /// <summary>تبديل اللغة ديناميكياً</summary>
    public static void SwitchLanguage(string language)
    {
        Initialize(language);
        LanguageChanged?.Invoke(null, language);
    }

    /// <summary>حدث تغيير اللغة — اشترك فيه لتحديث الواجهة</summary>
    public static event EventHandler<string>? LanguageChanged;

    // ==================== Get String ====================

    /// <summary>الحصول على نص مترجم بالمفتاح</summary>
    public static string Get(string key, params object[] args)
    {
        if (_strings.TryGetValue(_currentLanguage, out var dict) &&
            dict.TryGetValue(key, out var value))
        {
            return args.Length > 0 ? string.Format(value, args) : value;
        }

        // Fallback to English
        if (_strings.TryGetValue("en", out var enDict) &&
            enDict.TryGetValue(key, out var enValue))
        {
            return args.Length > 0 ? string.Format(enValue, args) : enValue;
        }

        return $"[{key}]"; // مفتاح غير موجود
    }

    // ==================== Apply RTL to Form ====================

    /// <summary>تطبيق اتجاه اللغة على نموذج كامل</summary>
    public static void ApplyDirectionToForm(Form form)
    {
        form.RightToLeft         = IsRtl ? RightToLeft.Yes : RightToLeft.No;
        form.RightToLeftLayout   = IsRtl;
        ApplyDirectionToControls(form.Controls);
    }

    public static void ApplyDirectionToControls(Control.ControlCollection controls)
    {
        foreach (Control ctrl in controls)
        {
            ctrl.RightToLeft = IsRtl ? RightToLeft.Yes : RightToLeft.No;
            if (ctrl.HasChildren)
                ApplyDirectionToControls(ctrl.Controls);
        }
    }

    // ==================== String Tables ====================

    private static void LoadStrings()
    {
        _strings["ar"] = new Dictionary<string, string>
        {
            // ---- تطبيق عام ----
            ["AppTitle"]              = "نظام تحليل الحركة الرياضية",
            ["AppSubtitle"]           = "Sport Motion Analysis System",
            ["Ok"]                    = "موافق",
            ["Cancel"]                = "إلغاء",
            ["Save"]                  = "حفظ",
            ["Delete"]                = "حذف",
            ["Edit"]                  = "تعديل",
            ["Add"]                   = "إضافة",
            ["Close"]                 = "إغلاق",
            ["Back"]                  = "رجوع",
            ["Next"]                  = "التالي",
            ["Search"]                = "بحث",
            ["Loading"]               = "جارٍ التحميل...",
            ["Error"]                 = "خطأ",
            ["Warning"]               = "تحذير",
            ["Success"]               = "نجاح",
            ["Yes"]                   = "نعم",
            ["No"]                    = "لا",
            ["Refresh"]               = "تحديث",

            // ---- تسجيل الدخول ----
            ["Login"]                 = "تسجيل الدخول",
            ["Username"]              = "اسم المستخدم",
            ["Password"]              = "كلمة المرور",
            ["LoginButton"]           = "دخول",
            ["InvalidCredentials"]    = "اسم المستخدم أو كلمة المرور غير صحيحة",
            ["AccountDisabled"]       = "الحساب معطل. تواصل مع المسؤول",
            ["WelcomeBack"]           = "مرحباً {0}!",

            // ---- تنقل رئيسي ----
            ["NavDashboard"]          = "لوحة التحكم",
            ["NavAnalysis"]           = "تحليل مباشر",
            ["NavVideo"]              = "تحليل فيديو",
            ["NavAthletes"]           = "الرياضيون",
            ["NavReports"]            = "التقارير",
            ["NavCalibration"]        = "المعايرة",
            ["NavSettings"]           = "الإعدادات",
            ["NavUsers"]              = "المستخدمون",

            // ---- تحليل ----
            ["StartAnalysis"]         = "بدء التحليل",
            ["StopAnalysis"]          = "إيقاف",
            ["PauseAnalysis"]         = "إيقاف مؤقت",
            ["SaveSession"]           = "حفظ الجلسة",
            ["SelectCamera"]          = "اختر الكاميرا",
            ["SelectAthlete"]         = "اختر الرياضي",
            ["SelectMovement"]        = "اختر نوع الحركة",
            ["FpsLabel"]              = "السرعة: {0} FPS",
            ["ServerConnected"]       = "AI متصل ✓",
            ["ServerDisconnected"]    = "AI غير متصل ✗",
            ["NoPersonDetected"]      = "لم يُكتشف شخص",
            ["Score"]                 = "الدرجة: {0}/100",
            ["SessionSaved"]          = "تم حفظ الجلسة بنجاح",

            // ---- المفاصل ----
            ["KneeLeft"]              = "ركبة يسار",
            ["KneeRight"]             = "ركبة يمين",
            ["HipLeft"]               = "ورك يسار",
            ["HipRight"]              = "ورك يمين",
            ["ShoulderLeft"]          = "كتف يسار",
            ["ShoulderRight"]         = "كتف يمين",
            ["ElbowLeft"]             = "كوع يسار",
            ["ElbowRight"]            = "كوع يمين",
            ["AnkleLeft"]             = "كاحل يسار",
            ["AnkleRight"]            = "كاحل يمين",

            // ---- توصيات ----
            ["RecommendBendMore"]     = "ثني {0} أكثر بـ {1}°",
            ["RecommendStraighten"]   = "مد {0} بمقدار {1}°",
            ["RecommendGood"]         = "{0}: ممتاز! ضمن النطاق المثالي",
            ["RecommendWarning"]      = "{0}: يحتاج تعديل طفيف ({1}°)",
            ["RecommendError"]        = "{0}: انحراف كبير! ({1}°)",

            // ---- الرياضيون ----
            ["AddAthlete"]            = "إضافة رياضي",
            ["EditAthlete"]           = "تعديل بيانات الرياضي",
            ["DeleteAthlete"]         = "حذف الرياضي",
            ["AthleteName"]           = "الاسم",
            ["AthleteAge"]            = "العمر",
            ["AthleteGender"]         = "الجنس",
            ["AthleteWeight"]         = "الوزن (كغ)",
            ["AthleteHeight"]         = "الطول (سم)",
            ["AthleteSport"]          = "الرياضة",
            ["Male"]                  = "ذكر",
            ["Female"]                = "أنثى",

            // ---- التقارير ----
            ["GenerateReport"]        = "إنشاء تقرير",
            ["ExportPDF"]             = "تصدير PDF",
            ["ExportExcel"]           = "تصدير Excel",
            ["ExportCSV"]             = "تصدير CSV",
            ["PrintReport"]           = "طباعة",
            ["ReportGenerated"]       = "تم إنشاء التقرير بنجاح",

            // ---- الإعدادات ----
            ["Language"]              = "اللغة",
            ["Arabic"]                = "العربية",
            ["English"]               = "English",
            ["CameraSettings"]        = "إعدادات الكاميرا",
            ["AISettings"]            = "إعدادات الذكاء الاصطناعي",
            ["AlertSettings"]         = "إعدادات التنبيهات",
            ["RestartRequired"]       = "يتطلب إعادة التشغيل",

            // ---- خطأ / تحذير ----
            ["ErrPythonServer"]       = "Python Server غير متصل. تأكد من تشغيله.",
            ["ErrCamera"]             = "لا يمكن الوصول للكاميرا رقم {0}",
            ["ErrDatabase"]           = "خطأ في قاعدة البيانات: {0}",
            ["ErrSaveSession"]        = "فشل حفظ الجلسة: {0}",
            ["ErrGenerateReport"]     = "فشل إنشاء التقرير: {0}",
        };

        _strings["en"] = new Dictionary<string, string>
        {
            ["AppTitle"]              = "Sport Motion Analysis System",
            ["AppSubtitle"]           = "Sport Motion Analysis System",
            ["Ok"]                    = "OK",
            ["Cancel"]                = "Cancel",
            ["Save"]                  = "Save",
            ["Delete"]                = "Delete",
            ["Edit"]                  = "Edit",
            ["Add"]                   = "Add",
            ["Close"]                 = "Close",
            ["Back"]                  = "Back",
            ["Next"]                  = "Next",
            ["Search"]                = "Search",
            ["Loading"]               = "Loading...",
            ["Error"]                 = "Error",
            ["Warning"]               = "Warning",
            ["Success"]               = "Success",
            ["Yes"]                   = "Yes",
            ["No"]                    = "No",
            ["Refresh"]               = "Refresh",
            ["Login"]                 = "Login",
            ["Username"]              = "Username",
            ["Password"]              = "Password",
            ["LoginButton"]           = "Sign In",
            ["InvalidCredentials"]    = "Invalid username or password",
            ["AccountDisabled"]       = "Account disabled. Contact administrator",
            ["WelcomeBack"]           = "Welcome back, {0}!",
            ["NavDashboard"]          = "Dashboard",
            ["NavAnalysis"]           = "Live Analysis",
            ["NavVideo"]              = "Video Analysis",
            ["NavAthletes"]           = "Athletes",
            ["NavReports"]            = "Reports",
            ["NavCalibration"]        = "Calibration",
            ["NavSettings"]           = "Settings",
            ["NavUsers"]              = "Users",
            ["StartAnalysis"]         = "Start Analysis",
            ["StopAnalysis"]          = "Stop",
            ["PauseAnalysis"]         = "Pause",
            ["SaveSession"]           = "Save Session",
            ["SelectCamera"]          = "Select Camera",
            ["SelectAthlete"]         = "Select Athlete",
            ["SelectMovement"]        = "Select Movement",
            ["FpsLabel"]              = "Speed: {0} FPS",
            ["ServerConnected"]       = "AI Connected ✓",
            ["ServerDisconnected"]    = "AI Disconnected ✗",
            ["NoPersonDetected"]      = "No person detected",
            ["Score"]                 = "Score: {0}/100",
            ["SessionSaved"]          = "Session saved successfully",
            ["KneeLeft"]              = "Left Knee",
            ["KneeRight"]             = "Right Knee",
            ["HipLeft"]               = "Left Hip",
            ["HipRight"]              = "Right Hip",
            ["ShoulderLeft"]          = "Left Shoulder",
            ["ShoulderRight"]         = "Right Shoulder",
            ["ElbowLeft"]             = "Left Elbow",
            ["ElbowRight"]            = "Right Elbow",
            ["AnkleLeft"]             = "Left Ankle",
            ["AnkleRight"]            = "Right Ankle",
            ["RecommendBendMore"]     = "Bend {0} more by {1}°",
            ["RecommendStraighten"]   = "Straighten {0} by {1}°",
            ["RecommendGood"]         = "{0}: Excellent! Within ideal range",
            ["RecommendWarning"]      = "{0}: Minor adjustment needed ({1}°)",
            ["RecommendError"]        = "{0}: Major deviation! ({1}°)",
            ["AddAthlete"]            = "Add Athlete",
            ["EditAthlete"]           = "Edit Athlete",
            ["DeleteAthlete"]         = "Delete Athlete",
            ["AthleteName"]           = "Name",
            ["AthleteAge"]            = "Age",
            ["AthleteGender"]         = "Gender",
            ["AthleteWeight"]         = "Weight (kg)",
            ["AthleteHeight"]         = "Height (cm)",
            ["AthleteSport"]          = "Sport",
            ["Male"]                  = "Male",
            ["Female"]                = "Female",
            ["GenerateReport"]        = "Generate Report",
            ["ExportPDF"]             = "Export PDF",
            ["ExportExcel"]           = "Export Excel",
            ["ExportCSV"]             = "Export CSV",
            ["PrintReport"]           = "Print",
            ["ReportGenerated"]       = "Report generated successfully",
            ["Language"]              = "Language",
            ["Arabic"]                = "Arabic",
            ["English"]               = "English",
            ["CameraSettings"]        = "Camera Settings",
            ["AISettings"]            = "AI Settings",
            ["AlertSettings"]         = "Alert Settings",
            ["RestartRequired"]       = "Restart Required",
            ["ErrPythonServer"]       = "Python Server not connected. Make sure it is running.",
            ["ErrCamera"]             = "Cannot access camera {0}",
            ["ErrDatabase"]           = "Database error: {0}",
            ["ErrSaveSession"]        = "Failed to save session: {0}",
            ["ErrGenerateReport"]     = "Failed to generate report: {0}",
        };
    }
}
