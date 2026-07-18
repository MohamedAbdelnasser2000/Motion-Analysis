using System.Drawing;
using System.Drawing.Text;

namespace SportMotionAnalysis.UI.Themes;

/// <summary>
/// نظام الألوان والتصميم الموحد — Kinetic Precision
/// High-Contrast Dark Mode optimized for biomechanical analysis
/// Primary: #adc6ff (Blue) | Secondary: #4edea3 (Green) | Tertiary: #ffb95f (Amber)
/// </summary>
public static class AppTheme
{
    // ==================== Mode ====================
    public static bool IsDarkMode = true; // Dark mode is the default

    // ==================== Surface / Background (Tonal Layering) ====================

    /// <summary>Floor of the application — deepest background</summary>
    public static Color Background           = ColorTranslator.FromHtml("#0b1326");

    /// <summary>Surface — main surface color</summary>
    public static Color Surface              = ColorTranslator.FromHtml("#0b1326");

    /// <summary>Surface Container — cards, panels base</summary>
    public static Color SurfaceContainer     = ColorTranslator.FromHtml("#171f33");

    /// <summary>Surface Container Low — sidebar, secondary areas</summary>
    public static Color SurfaceContainerLow  = ColorTranslator.FromHtml("#131b2e");

    /// <summary>Surface Container High — elevated cards, headers</summary>
    public static Color SurfaceContainerHigh = ColorTranslator.FromHtml("#222a3d");

    /// <summary>Surface Container Highest — inputs, hover states</summary>
    public static Color SurfaceContainerHighest = ColorTranslator.FromHtml("#2d3449");

    /// <summary>Surface Container Lowest — status bar, deepest areas</summary>
    public static Color SurfaceContainerLowest = ColorTranslator.FromHtml("#060e20");

    /// <summary>Surface Bright — bright surface for hover</summary>
    public static Color SurfaceBright        = ColorTranslator.FromHtml("#31394d");

    /// <summary>Surface Variant — alternative surface</summary>
    public static Color SurfaceVariant       = ColorTranslator.FromHtml("#2d3449");

    /// <summary>خلفية بديلة (SurfaceAlt = SurfaceContainerHigh)</summary>
    public static Color SurfaceAlt           = ColorTranslator.FromHtml("#222a3d");

    // ==================== Primary ====================

    /// <summary>Primary Blue — الأزرق الرئيسي للتركيز والإجراءات</summary>
    public static Color Primary              = ColorTranslator.FromHtml("#adc6ff");

    /// <summary>Primary Container — للأزرار والتمييز</summary>
    public static Color PrimaryContainer     = ColorTranslator.FromHtml("#4d8eff");

    /// <summary>Primary Light — hover state (= PrimaryContainer)</summary>
    public static Color PrimaryLight         = ColorTranslator.FromHtml("#4d8eff");

    /// <summary>Primary Dark — on-primary</summary>
    public static Color PrimaryDark          = ColorTranslator.FromHtml("#002e6a");

    /// <summary>On Primary — text on primary</summary>
    public static Color OnPrimary            = ColorTranslator.FromHtml("#002e6a");

    /// <summary>Inverse Primary</summary>
    public static Color InversePrimary       = ColorTranslator.FromHtml("#005ac2");

    /// <summary>Surface Tint — tinted primary</summary>
    public static Color SurfaceTint          = ColorTranslator.FromHtml("#adc6ff");

    // ==================== Secondary (Green) ====================

    /// <summary>Secondary Green — Emerald for data differentiation</summary>
    public static Color Secondary            = ColorTranslator.FromHtml("#4edea3");

    /// <summary>Secondary Container</summary>
    public static Color SecondaryContainer   = ColorTranslator.FromHtml("#00a572");

    /// <summary>On Secondary Container</summary>
    public static Color OnSecondaryContainer = ColorTranslator.FromHtml("#00311f");

    /// <summary>On Secondary</summary>
    public static Color OnSecondary          = ColorTranslator.FromHtml("#003824");

    /// <summary>Accent — alias for Secondary</summary>
    public static Color Accent               = ColorTranslator.FromHtml("#4edea3");

    /// <summary>Accent Light — alias for Secondary Fixed</summary>
    public static Color AccentLight          = ColorTranslator.FromHtml("#6ffbbe");

    // ==================== Tertiary (Amber) ====================

    /// <summary>Tertiary Amber — accent for warnings and data streams</summary>
    public static Color Tertiary             = ColorTranslator.FromHtml("#ffb95f");

    /// <summary>Tertiary Container</summary>
    public static Color TertiaryContainer    = ColorTranslator.FromHtml("#ca8100");

    /// <summary>On Tertiary</summary>
    public static Color OnTertiary           = ColorTranslator.FromHtml("#472a00");

    // ==================== Text ====================

    /// <summary>On Surface — primary text on dark backgrounds</summary>
    public static Color TextPrimary          = ColorTranslator.FromHtml("#dae2fd");

    /// <summary>On Surface Variant — secondary/muted text</summary>
    public static Color TextSecondary        = ColorTranslator.FromHtml("#c2c6d6");

    /// <summary>Text on primary/accent backgrounds</summary>
    public static Color TextLight            = ColorTranslator.FromHtml("#002e6a");

    /// <summary>On Background</summary>
    public static Color OnBackground         = ColorTranslator.FromHtml("#dae2fd");

    /// <summary>On Surface</summary>
    public static Color OnSurface            = ColorTranslator.FromHtml("#dae2fd");

    /// <summary>On Surface Variant</summary>
    public static Color OnSurfaceVariant     = ColorTranslator.FromHtml("#c2c6d6");

    // ==================== Borders & Outlines ====================

    /// <summary>Outline Variant — subtle borders</summary>
    public static Color Border               = ColorTranslator.FromHtml("#424754");

    /// <summary>Outline — stronger borders</summary>
    public static Color BorderDark           = ColorTranslator.FromHtml("#8c909f");

    /// <summary>Outline alias</summary>
    public static Color Outline              = ColorTranslator.FromHtml("#8c909f");

    /// <summary>Outline Variant alias</summary>
    public static Color OutlineVariant       = ColorTranslator.FromHtml("#424754");

    // ==================== Status / Semantic Colors ====================

    /// <summary>Green — ضمن النطاق المثالي / نجاح</summary>
    public static Color StatusGreen          = ColorTranslator.FromHtml("#4edea3");

    /// <summary>Green Background</summary>
    public static Color StatusGreenBg        = ColorTranslator.FromHtml("#003824");

    /// <summary>Yellow/Amber — تحذير</summary>
    public static Color StatusYellow         = ColorTranslator.FromHtml("#ffb95f");

    /// <summary>Yellow Background</summary>
    public static Color StatusYellowBg       = ColorTranslator.FromHtml("#472a00");

    /// <summary>Red — خطأ</summary>
    public static Color StatusRed            = ColorTranslator.FromHtml("#ffb4ab");

    /// <summary>Red Background</summary>
    public static Color StatusRedBg          = ColorTranslator.FromHtml("#93000a");

    /// <summary>Gray — منخفض الأهمية</summary>
    public static Color StatusGray           = ColorTranslator.FromHtml("#8c909f");

    /// <summary>Error</summary>
    public static Color Error                = ColorTranslator.FromHtml("#ffb4ab");

    /// <summary>Error Container</summary>
    public static Color ErrorContainer       = ColorTranslator.FromHtml("#93000a");

    /// <summary>On Error</summary>
    public static Color OnError              = ColorTranslator.FromHtml("#690005");

    // ==================== Skeleton Colors ====================

    /// <summary>لون المفاصل في النطاق المثالي</summary>
    public static Color SkeletonGood         = ColorTranslator.FromHtml("#4edea3");

    /// <summary>لون المفاصل في منطقة التحذير</summary>
    public static Color SkeletonWarning      = ColorTranslator.FromHtml("#ffb95f");

    /// <summary>لون المفاصل في منطقة الخطأ</summary>
    public static Color SkeletonError        = ColorTranslator.FromHtml("#ffb4ab");

    /// <summary>لون خطوط الهيكل</summary>
    public static Color SkeletonLine         = ColorTranslator.FromHtml("#adc6ff");

    // ==================== Font Sizes ====================
    public const float FontSizeXS   = 8f;
    public const float FontSizeSM   = 9f;
    public const float FontSizeMD   = 10f;
    public const float FontSizeLG   = 12f;
    public const float FontSizeXL   = 14f;
    public const float FontSizeXXL  = 18f;
    public const float FontSizeHero = 24f;
    public const float FontSizeDisplay = 32f;

    /// <summary>Label size per design system (12px)</summary>
    public const float FontSizeLabel   = 9f;
    /// <summary>Caption size per design system (12px)</summary>
    public const float FontSizeCaption = 9f;
    /// <summary>Body size per design system (14px)</summary>
    public const float FontSizeBody    = 10.5f;
    /// <summary>Subheading size per design system (18px)</summary>
    public const float FontSizeSubheading = 13.5f;
    /// <summary>Headline size per design system (24px)</summary>
    public const float FontSizeHeadline = 18f;

    // ==================== Border Radius ====================
    public const int RadiusSM  = 4;   // 0.25rem
    public const int RadiusMD  = 8;   // 0.5rem
    public const int RadiusLG  = 12;  // 0.75rem
    public const int RadiusXL  = 16;  // 1rem
    public const int RadiusXXL = 24;  // 1.5rem

    // ==================== Spacing ====================
    public const int SpacingXS = 4;
    public const int SpacingSM = 8;
    public const int SpacingMD = 16;
    public const int SpacingLG = 24;
    public const int SpacingXL = 32;

    /// <summary>Sidebar width (expanded)</summary>
    public const int SidebarWidth = 240;
    /// <summary>Sidebar width (collapsed)</summary>
    public const int SidebarCollapsed = 64;
    /// <summary>Top header height</summary>
    public const int HeaderHeight = 64;
    /// <summary>Status bar height</summary>
    public const int StatusBarHeight = 32;
    /// <summary>Container padding</summary>
    public const int ContainerPadding = 24;
    /// <summary>Card padding</summary>
    public const int CardPadding = 16;

    // ==================== Font Helpers ====================

    /// <summary>الخط الرئيسي — Inter أو Tajawal (عربي) أو Segoe UI</summary>
    public static Font GetFont(float size = FontSizeMD, FontStyle style = FontStyle.Regular)
    {
        // Try Inter first (design system font)
        string[] fontFamilies = { "Inter", "Tajawal", "Segoe UI", "Tahoma" };
        foreach (var family in fontFamilies)
        {
            try
            {
                var font = new Font(family, size, style, GraphicsUnit.Point);
                if (font.Name.Equals(family, StringComparison.OrdinalIgnoreCase)
                    || font.Name.Equals(family, StringComparison.InvariantCultureIgnoreCase))
                    return font;
                font.Dispose();
            }
            catch { /* try next */ }
        }
        return new Font(SystemFonts.DefaultFont.FontFamily, size, style, GraphicsUnit.Point);
    }

    public static Font FontBold(float size = FontSizeMD)    => GetFont(size, FontStyle.Bold);
    public static Font FontRegular(float size = FontSizeMD) => GetFont(size, FontStyle.Regular);
    public static Font FontSmall()                           => GetFont(FontSizeSM);
    public static Font FontLarge()                           => GetFont(FontSizeLG, FontStyle.Bold);
    public static Font FontHero()                            => GetFont(FontSizeHero, FontStyle.Bold);

    /// <summary>Display font — large headlines</summary>
    public static Font FontDisplay() => GetFont(FontSizeDisplay, FontStyle.Bold);
    /// <summary>Headline font</summary>
    public static Font FontHeadline() => GetFont(FontSizeHeadline, FontStyle.Bold);
    /// <summary>Subheading font</summary>
    public static Font FontSubheading() => GetFont(FontSizeSubheading, FontStyle.Bold);
    /// <summary>Body font</summary>
    public static Font FontBody() => GetFont(FontSizeBody);
    /// <summary>Label font — uppercase tracking</summary>
    public static Font FontLabel() => GetFont(FontSizeLabel, FontStyle.Bold);
    /// <summary>Caption font</summary>
    public static Font FontCaption() => GetFont(FontSizeCaption);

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
                ApplyPrimaryButton(btn);
                break;

            case Label lbl when lbl.Tag?.ToString() == "heading":
                lbl.ForeColor = Primary;
                lbl.Font      = FontBold(FontSizeXL);
                break;

            case Label lbl when lbl.Tag?.ToString() == "subheading":
                lbl.ForeColor = OnSurface;
                lbl.Font      = FontSubheading();
                break;

            case Label lbl when lbl.Tag?.ToString() == "caption":
                lbl.ForeColor = OnSurfaceVariant;
                lbl.Font      = FontCaption();
                break;

            case Label lbl:
                lbl.ForeColor = TextPrimary;
                lbl.Font      = GetFont();
                break;

            case TextBox tb:
                tb.BackColor   = SurfaceContainerLowest;
                tb.ForeColor   = TextPrimary;
                tb.BorderStyle = BorderStyle.FixedSingle;
                tb.Font        = GetFont();
                break;

            case ComboBox cb:
                cb.BackColor   = SurfaceContainer;
                cb.ForeColor   = TextPrimary;
                cb.FlatStyle   = FlatStyle.Flat;
                cb.Font        = GetFont();
                break;

            case DataGridView dgv:
                dgv.BackgroundColor       = SurfaceContainerLow;
                dgv.GridColor             = OutlineVariant;
                dgv.ColumnHeadersDefaultCellStyle.BackColor   = SurfaceContainerHigh;
                dgv.ColumnHeadersDefaultCellStyle.ForeColor   = OnSurfaceVariant;
                dgv.ColumnHeadersDefaultCellStyle.Font        = FontLabel();
                dgv.DefaultCellStyle.BackColor                = SurfaceContainer;
                dgv.DefaultCellStyle.ForeColor                = OnSurface;
                dgv.DefaultCellStyle.SelectionBackColor       = PrimaryContainer;
                dgv.DefaultCellStyle.SelectionForeColor       = OnPrimary;
                dgv.AlternatingRowsDefaultCellStyle.BackColor = SurfaceContainerLow;
                dgv.DefaultCellStyle.Font                     = GetFont(FontSizeSM);
                dgv.BorderStyle           = BorderStyle.None;
                dgv.EnableHeadersVisualStyles = false;
                dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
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

    /// <summary>تطبيق ستايل على زر رئيسي (Primary) — solid fill</summary>
    public static void ApplyPrimaryButton(Button btn)
    {
        btn.BackColor   = Primary;
        btn.ForeColor   = OnPrimary;
        btn.FlatStyle   = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatAppearance.MouseOverBackColor = PrimaryContainer;
        btn.Font        = GetFont(FontSizeMD, FontStyle.Bold);
        btn.Cursor      = Cursors.Hand;
    }

    /// <summary>تطبيق ستايل على زر ثانوي (Ghost/Outlined)</summary>
    public static void ApplySecondaryButton(Button btn)
    {
        btn.BackColor   = SurfaceContainerHighest;
        btn.ForeColor   = OnSurface;
        btn.FlatStyle   = FlatStyle.Flat;
        btn.FlatAppearance.BorderColor = OutlineVariant;
        btn.FlatAppearance.BorderSize  = 1;
        btn.FlatAppearance.MouseOverBackColor = SurfaceBright;
        btn.Font        = GetFont(FontSizeMD, FontStyle.Bold);
        btn.Cursor      = Cursors.Hand;
    }

    /// <summary>تطبيق ستايل على زر خطر (Error)</summary>
    public static void ApplyDangerButton(Button btn)
    {
        btn.BackColor   = Error;
        btn.ForeColor   = OnError;
        btn.FlatStyle   = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatAppearance.MouseOverBackColor = ErrorContainer;
        btn.Font        = GetFont(FontSizeMD, FontStyle.Bold);
        btn.Cursor      = Cursors.Hand;
    }

    /// <summary>تطبيق ستايل على زر نجاح (Success)</summary>
    public static void ApplySuccessButton(Button btn)
    {
        btn.BackColor   = Secondary;
        btn.ForeColor   = OnSecondary;
        btn.FlatStyle   = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatAppearance.MouseOverBackColor = SecondaryContainer;
        btn.Font        = GetFont(FontSizeMD, FontStyle.Bold);
        btn.Cursor      = Cursors.Hand;
    }

    /// <summary>تطبيق ستايل على زر تنقل في الشريط الجانبي</summary>
    public static void ApplyNavButton(Button btn, bool isActive = false)
    {
        if (isActive)
        {
            btn.BackColor = SecondaryContainer;
            btn.ForeColor = OnSurface;
            btn.Font      = GetFont(FontSizeMD, FontStyle.Bold);
        }
        else
        {
            btn.BackColor = Color.Transparent;
            btn.ForeColor = OnSurfaceVariant;
            btn.Font      = GetFont(FontSizeMD);
        }
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatAppearance.MouseOverBackColor = SurfaceContainerHighest;
        btn.Cursor      = Cursors.Hand;
        btn.TextAlign   = ContentAlignment.MiddleLeft;
        btn.Padding     = new Padding(CardPadding, 0, CardPadding, 0);
    }

    /// <summary>تطبيق ستايل Glass Card على Panel</summary>
    public static void ApplyGlassCard(Panel panel)
    {
        panel.BackColor = Color.FromArgb(153, 34, 42, 61); // rgba(34, 42, 61, 0.6)
        panel.Padding   = new Padding(CardPadding);
    }

    // ==================== Drawing Helpers ====================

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

    /// <summary>رسم بطاقة Glass Card</summary>
    public static void DrawGlassCard(Graphics g, Rectangle rect, int radius = RadiusXL)
    {
        // Fill with semi-transparent surface
        using var fillBrush = new SolidBrush(Color.FromArgb(153, 34, 42, 61));
        FillRoundedRectangle(g, fillBrush, rect, radius);

        // Border
        using var borderPen = new Pen(Color.FromArgb(51, 140, 144, 159), 1);
        DrawRoundedRectangle(g, borderPen, rect, radius);
    }

    private static System.Drawing.Drawing2D.GraphicsPath GetRoundedRectPath(Rectangle rect, int radius)
    {
        var path = new System.Drawing.Drawing2D.GraphicsPath();
        int d = radius * 2;
        if (d > rect.Width) d = rect.Width;
        if (d > rect.Height) d = rect.Height;
        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    // ==================== Mode Switching ====================

    public static void SetDarkMode(bool isDark)
    {
        IsDarkMode = isDark;
        if (IsDarkMode)
        {
            // Kinetic Precision Dark Mode (default)
            Background            = ColorTranslator.FromHtml("#0b1326");
            Surface               = ColorTranslator.FromHtml("#0b1326");
            SurfaceContainer      = ColorTranslator.FromHtml("#171f33");
            SurfaceContainerLow   = ColorTranslator.FromHtml("#131b2e");
            SurfaceContainerHigh  = ColorTranslator.FromHtml("#222a3d");
            SurfaceContainerHighest = ColorTranslator.FromHtml("#2d3449");
            SurfaceContainerLowest = ColorTranslator.FromHtml("#060e20");
            SurfaceBright         = ColorTranslator.FromHtml("#31394d");
            SurfaceAlt            = ColorTranslator.FromHtml("#222a3d");
            TextPrimary           = ColorTranslator.FromHtml("#dae2fd");
            TextSecondary         = ColorTranslator.FromHtml("#c2c6d6");
            OnSurface             = ColorTranslator.FromHtml("#dae2fd");
            OnSurfaceVariant      = ColorTranslator.FromHtml("#c2c6d6");
            OnBackground          = ColorTranslator.FromHtml("#dae2fd");
            Border                = ColorTranslator.FromHtml("#424754");
            BorderDark            = ColorTranslator.FromHtml("#8c909f");
            OutlineVariant        = ColorTranslator.FromHtml("#424754");
            Outline               = ColorTranslator.FromHtml("#8c909f");
        }
        else
        {
            // Medical Light Mode (future)
            Background            = ColorTranslator.FromHtml("#f8f9fc");
            Surface               = ColorTranslator.FromHtml("#ffffff");
            SurfaceContainer      = ColorTranslator.FromHtml("#eef1f8");
            SurfaceContainerLow   = ColorTranslator.FromHtml("#f2f4fa");
            SurfaceContainerHigh  = ColorTranslator.FromHtml("#e6e9f2");
            SurfaceContainerHighest = ColorTranslator.FromHtml("#dde1ec");
            SurfaceContainerLowest = ColorTranslator.FromHtml("#ffffff");
            SurfaceBright         = ColorTranslator.FromHtml("#f8f9fc");
            SurfaceAlt            = ColorTranslator.FromHtml("#e6e9f2");
            TextPrimary           = ColorTranslator.FromHtml("#1a1c20");
            TextSecondary         = ColorTranslator.FromHtml("#44474e");
            OnSurface             = ColorTranslator.FromHtml("#1a1c20");
            OnSurfaceVariant      = ColorTranslator.FromHtml("#44474e");
            OnBackground          = ColorTranslator.FromHtml("#1a1c20");
            Border                = ColorTranslator.FromHtml("#c4c6cf");
            BorderDark            = ColorTranslator.FromHtml("#74777f");
            OutlineVariant        = ColorTranslator.FromHtml("#c4c6cf");
            Outline               = ColorTranslator.FromHtml("#74777f");
        }
    }
}
