using System.Drawing;

namespace SportMotionAnalysis.UI.Themes;

/// <summary>
/// نظام الألوان والتصميم الموحد للتطبيق
/// Primary: #1A4D8F (أزرق داكن) | Accent: #C9A84C (ذهبي)
/// </summary>
public static class AppTheme
{
    // ==================== Color Palette ====================

    public static bool IsDarkMode = false;

    /// <summary>الأزرق الداكن الرئيسي — شريط التنقل والعناوين</summary>
    public static Color Primary      = ColorTranslator.FromHtml("#1A4D8F");

    /// <summary>أزرق فاتح للـ Hover</summary>
    public static Color PrimaryLight = ColorTranslator.FromHtml("#2A6AC4");

    /// <summary>أزرق داكن جداً للـ Active</summary>
    public static Color PrimaryDark  = ColorTranslator.FromHtml("#0F2F5A");

    /// <summary>الذهبي — التمييز والزوايا المثالية</summary>
    public static Color Accent       = ColorTranslator.FromHtml("#C9A84C");

    /// <summary>ذهبي فاتح</summary>
    public static Color AccentLight  = ColorTranslator.FromHtml("#E8C97A");

    /// <summary>خلفية المحتوى الرئيسي</summary>
    public static Color Background   = ColorTranslator.FromHtml("#F0F4F8");

    /// <summary>خلفية بيضاء للبطاقات والنماذج</summary>
    public static Color Surface      = ColorTranslator.FromHtml("#FFFFFF");

    /// <summary>خلفية ثانوية للأقسام</summary>
    public static Color SurfaceAlt   = ColorTranslator.FromHtml("#E8EDF5");

    /// <summary>نص داكن رئيسي</summary>
    public static Color TextPrimary  = ColorTranslator.FromHtml("#1A1A2E");

    /// <summary>نص ثانوي رمادي</summary>
    public static Color TextSecondary= ColorTranslator.FromHtml("#6B7A99");

    /// <summary>نص فاتح على خلفية داكنة</summary>
    public static Color TextLight    = ColorTranslator.FromHtml("#F0F4F8");

    /// <summary>حدود خفيفة</summary>
    public static Color Border       = ColorTranslator.FromHtml("#D1DCF0");

    /// <summary>حدود داكنة</summary>
    public static Color BorderDark   = ColorTranslator.FromHtml("#A8BBDA");

    // ==================== Status Colors ====================

    /// <summary>أخضر — ضمن النطاق المثالي</summary>
    public static Color StatusGreen  = ColorTranslator.FromHtml("#27AE60");

    /// <summary>أخضر فاتح للخلفية</summary>
    public static Color StatusGreenBg= ColorTranslator.FromHtml("#D5F5E3");

    /// <summary>أصفر/برتقالي — تحذير (±15°)</summary>
    public static Color StatusYellow = ColorTranslator.FromHtml("#F39C12");

    /// <summary>أصفر فاتح للخلفية</summary>
    public static Color StatusYellowBg=ColorTranslator.FromHtml("#FEF9E7");

    /// <summary>أحمر — خطأ (±30°+)</summary>
    public static Color StatusRed    = ColorTranslator.FromHtml("#E74C3C");

    /// <summary>أحمر فاتح للخلفية</summary>
    public static Color StatusRedBg  = ColorTranslator.FromHtml("#FDEDEC");

    /// <summary>رمادي — landmark منخفضة الثقة</summary>
    public static Color StatusGray   = ColorTranslator.FromHtml("#95A5A6");

    // ==================== Skeleton Colors ====================

    /// <summary>لون المفاصل في النطاق المثالي</summary>
    public static Color SkeletonGood    = ColorTranslator.FromHtml("#1A4D8F");

    /// <summary>لون المفاصل في منطقة التحذير</summary>
    public static Color SkeletonWarning = ColorTranslator.FromHtml("#C9A84C");

    /// <summary>لون المفاصل في منطقة الخطأ</summary>
    public static Color SkeletonError   = ColorTranslator.FromHtml("#E74C3C");

    /// <summary>لون خطوط الهيكل</summary>
    public static Color SkeletonLine    = ColorTranslator.FromHtml("#4A90D9");

    // ==================== Font Sizes ====================
    public const float FontSizeXS   = 8f;
    public const float FontSizeSM   = 9f;
    public const float FontSizeMD   = 10f;
    public const float FontSizeLG   = 12f;
    public const float FontSizeXL   = 14f;
    public const float FontSizeXXL  = 18f;
    public const float FontSizeHero = 24f;

    // ==================== Border Radius (for drawing) ====================
    public const int RadiusSM = 4;
    public const int RadiusMD = 8;
    public const int RadiusLG = 12;

    // ==================== Spacing ====================
    public const int SpacingXS = 4;
    public const int SpacingSM = 8;
    public const int SpacingMD = 16;
    public const int SpacingLG = 24;
    public const int SpacingXL = 32;

    // ==================== Font Helpers ====================

    /// <summary>خط عربي رئيسي (Cairo أو Segoe UI كبديل)</summary>
    public static Font GetFont(float size = FontSizeMD, FontStyle style = FontStyle.Regular)
    {
        // محاولة Cairo (عربي) ثم Segoe UI كبديل
        try
        {
            return new Font("Cairo", size, style, GraphicsUnit.Point);
        }
        catch
        {
            try { return new Font("Tahoma", size, style, GraphicsUnit.Point); }
            catch { return new Font(SystemFonts.DefaultFont.FontFamily, size, style, GraphicsUnit.Point); }
        }
    }

    public static Font FontBold(float size = FontSizeMD)    => GetFont(size, FontStyle.Bold);
    public static Font FontRegular(float size = FontSizeMD) => GetFont(size, FontStyle.Regular);
    public static Font FontSmall()                           => GetFont(FontSizeSM);
    public static Font FontLarge()                           => GetFont(FontSizeLG, FontStyle.Bold);
    public static Font FontHero()                            => GetFont(FontSizeHero, FontStyle.Bold);

    // ==================== Apply Theme to Controls ====================

    /// <summary>تطبيق Theme على نموذج كامل</summary>
    public static void ApplyToForm(Form form)
    {
        form.BackColor = Background;
        form.ForeColor = TextPrimary;
        form.Font      = GetFont();
        ApplyToControls(form.Controls);
    }

    /// <summary>تطبيق Theme بشكل recursive على جميع Controls</summary>
    public static void ApplyToControls(Control.ControlCollection controls)
    {
        foreach (Control ctrl in controls)
        {
            ApplyToControl(ctrl);
            if (ctrl.HasChildren)
                ApplyToControls(ctrl.Controls);
        }
    }

    private static void ApplyToControl(Control ctrl)
    {
        switch (ctrl)
        {
            case Button btn:
                btn.BackColor   = Primary;
                btn.ForeColor   = TextLight;
                btn.FlatStyle   = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.Font        = GetFont(FontSizeMD, FontStyle.Bold);
                btn.Cursor      = Cursors.Hand;
                break;

            case Label lbl when lbl.Tag?.ToString() == "heading":
                lbl.ForeColor = Primary;
                lbl.Font      = FontBold(FontSizeXL);
                break;

            case Label lbl:
                lbl.ForeColor = TextPrimary;
                lbl.Font      = GetFont();
                break;

            case TextBox tb:
                tb.BackColor   = Surface;
                tb.ForeColor   = TextPrimary;
                tb.BorderStyle = BorderStyle.FixedSingle;
                tb.Font        = GetFont();
                break;

            case ComboBox cb:
                cb.BackColor   = Surface;
                cb.ForeColor   = TextPrimary;
                cb.FlatStyle   = FlatStyle.Flat;
                cb.Font        = GetFont();
                break;

            case DataGridView dgv:
                dgv.BackgroundColor       = Surface;
                dgv.GridColor             = Border;
                dgv.ColumnHeadersDefaultCellStyle.BackColor   = Primary;
                dgv.ColumnHeadersDefaultCellStyle.ForeColor   = TextLight;
                dgv.ColumnHeadersDefaultCellStyle.Font        = FontBold(FontSizeSM);
                dgv.AlternatingRowsDefaultCellStyle.BackColor = SurfaceAlt;
                dgv.DefaultCellStyle.Font                     = GetFont(FontSizeSM);
                dgv.BorderStyle           = BorderStyle.None;
                dgv.EnableHeadersVisualStyles = false;
                break;

            case Panel pnl:
                pnl.BackColor = Background;
                break;

            case GroupBox grp:
                grp.ForeColor = Primary;
                grp.Font      = FontBold();
                break;
        }
    }

    /// <summary>تطبيق ستايل على زر رئيسي (Primary)</summary>
    public static void ApplyPrimaryButton(Button btn)
    {
        btn.BackColor   = Primary;
        btn.ForeColor   = TextLight;
        btn.FlatStyle   = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.Font        = GetFont(FontSizeMD, FontStyle.Bold);
        btn.Cursor      = Cursors.Hand;
    }

    /// <summary>تطبيق ستايل على زر ثانوي (Outlined)</summary>
    public static void ApplySecondaryButton(Button btn)
    {
        btn.BackColor   = Surface;
        btn.ForeColor   = Primary;
        btn.FlatStyle   = FlatStyle.Flat;
        btn.FlatAppearance.BorderColor = Primary;
        btn.FlatAppearance.BorderSize  = 1;
        btn.Font        = GetFont(FontSizeMD, FontStyle.Bold);
        btn.Cursor      = Cursors.Hand;
    }

    /// <summary>تطبيق ستايل على زر خطر (Danger)</summary>
    public static void ApplyDangerButton(Button btn)
    {
        btn.BackColor   = StatusRed;
        btn.ForeColor   = Color.White;
        btn.FlatStyle   = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.Font        = GetFont(FontSizeMD, FontStyle.Bold);
        btn.Cursor      = Cursors.Hand;
    }

    /// <summary>تطبيق ستايل على زر نجاح (Success)</summary>
    public static void ApplySuccessButton(Button btn)
    {
        btn.BackColor   = StatusGreen;
        btn.ForeColor   = Color.White;
        btn.FlatStyle   = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.Font        = GetFont(FontSizeMD, FontStyle.Bold);
        btn.Cursor      = Cursors.Hand;
    }

    /// <summary>رسم مستطيل بزوايا مدورة</summary>
    public static void DrawRoundedRectangle(Graphics g, Pen pen, Rectangle rect, int radius)
    {
        using var path = GetRoundedRectPath(rect, radius);
        g.DrawPath(pen, path);
    }

    /// <summary>رسم مستطيل مملوء بزوايا مدورة</summary>
    public static void FillRoundedRectangle(Graphics g, Brush brush, Rectangle rect, int radius)
    {
        using var path = GetRoundedRectPath(rect, radius);
        g.FillPath(brush, path);
    }

    private static System.Drawing.Drawing2D.GraphicsPath GetRoundedRectPath(Rectangle rect, int radius)
    {
        var path = new System.Drawing.Drawing2D.GraphicsPath();
        int d = radius * 2;
        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    public static void SetDarkMode(bool isDark)
    {
        IsDarkMode = isDark;
        if (IsDarkMode)
        {
            Background = ColorTranslator.FromHtml("#121212");
            Surface = ColorTranslator.FromHtml("#1E1E1E");
            SurfaceAlt = ColorTranslator.FromHtml("#2D2D2D");
            TextPrimary = ColorTranslator.FromHtml("#E0E0E0");
            TextSecondary = ColorTranslator.FromHtml("#A0A0A0");
            Border = ColorTranslator.FromHtml("#333333");
            BorderDark = ColorTranslator.FromHtml("#555555");
        }
        else
        {
            Background = ColorTranslator.FromHtml("#F0F4F8");
            Surface = ColorTranslator.FromHtml("#FFFFFF");
            SurfaceAlt = ColorTranslator.FromHtml("#E8EDF5");
            TextPrimary = ColorTranslator.FromHtml("#1A1A2E");
            TextSecondary = ColorTranslator.FromHtml("#6B7A99");
            Border = ColorTranslator.FromHtml("#D1DCF0");
            BorderDark = ColorTranslator.FromHtml("#A8BBDA");
        }
    }
}
