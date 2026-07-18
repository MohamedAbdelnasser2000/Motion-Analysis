using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Serilog;
using SportMotionAnalysis.Core.Configuration;
using SportMotionAnalysis.Core.Extensions;
using SportMotionAnalysis.Data;
using SportMotionAnalysis.Data.Repositories;
using SportMotionAnalysis.Localization;
using SportMotionAnalysis.UI.Themes;
using SportMotionAnalysis.Core.Models;
using SportMotionAnalysis.Core.Interfaces;
using SportMotionAnalysis.Core.Services;
using SportMotionAnalysis.Forms;
using System.Globalization;

namespace SportMotionAnalysis;

internal static class Program
{
    /// <summary>
    /// نقطة البداية الرئيسية للتطبيق
    /// يُهيئ: IConfiguration + Logging + DI Container + DB + Language + UI
    /// </summary>
    [STAThread]
    static void Main()
    {
        // إعدادات Windows Forms يجب أن تكون أول سطر
        ApplicationConfiguration.Initialize();

        // ---- 1. بناء IConfiguration (appsettings.json + appsettings.user.json) ----
        var configuration = BuildConfiguration();

        // ---- 2. إعداد Serilog من IConfiguration ----
        var logPath = configuration["Logging:File:Path"]
                      ?? Path.Combine("logs", "motion-analysis-.log");
        logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, logPath);
        Directory.CreateDirectory(Path.GetDirectoryName(logPath)!);

        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(configuration)
            .MinimumLevel.Debug()
            .WriteTo.File(
                logPath,
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: configuration.GetValue<int>("Logging:File:RetainedFileCountLimit", 30),
                outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
            .WriteTo.Console(
                outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
            .CreateLogger();

        Log.Information("=== Sport Motion Analysis System Starting ===");
        Log.Information("Configuration loaded from: appsettings.json + appsettings.user.json");

        ServiceProvider? provider = null;
        try
        {
            // ---- 3. إعداد DI Container ----
            var services = new ServiceCollection();
            ConfigureServices(services, configuration);
            provider = services.BuildServiceProvider();

            // ---- 4. تهيئة قاعدة البيانات ----
            using (var scope = provider.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                InitializeDatabase(db);
            }

            // ---- 5. تحميل الإعدادات واللغة ----
            var uiConfig = provider.GetRequiredService<IOptions<UiConfig>>().Value;
            LocalizationManager.Initialize(uiConfig.Language);
            AppTheme.SetDarkMode(uiConfig.Theme.Equals("Dark", StringComparison.OrdinalIgnoreCase));
            Log.Information("Language: {Lang} | Theme: {Theme}", uiConfig.Language, uiConfig.Theme);

            // إذا كان هناك override محفوظ في AppSettings DB — يأخذ الأولوية على appsettings.json
            using (var scope = provider.CreateScope())
            {
                var settingRepo = scope.ServiceProvider.GetRequiredService<AppSettingRepository>();
                var lang = settingRepo.GetValueAsync(AppSetting.Keys.Language).GetAwaiter().GetResult();
                if (!string.IsNullOrWhiteSpace(lang))
                    LocalizationManager.Initialize(lang);
            }

            // ---- 6. تحديث AppRuntimeSettings من IOptions ----
            var runtimeSettings = provider.GetRequiredService<AppRuntimeSettings>();
            var pythonConfig    = provider.GetRequiredService<IOptions<PythonServerConfig>>().Value;
            runtimeSettings.AiServerUrl = pythonConfig.Url;
            runtimeSettings.PythonServerDirectory = ResolvePythonServerDirectory();

            // ---- 6.5. تشغيل سيرفر Python إذا AutoStart مُفعَّل ----
            if (pythonConfig.AutoStart)
            {
                var serverManager = provider.GetRequiredService<PoseServerManager>();
                serverManager.StartServer();
            }

            // ---- 7. إعدادات Global Exception Handlers ----
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException     += OnThreadException;
            AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;

            // ---- 8. تشغيل التطبيق ----
            Log.Information("Launching LoginForm...");
            var loginForm = provider.GetRequiredService<LoginForm>();
            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                Log.Information("Login successful. Launching MainForm...");
                Application.Run(provider.GetRequiredService<MainForm>());
            }
            else
            {
                Log.Information("Login cancelled or failed. Exiting.");
            }
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Fatal error during startup");
            MessageBox.Show(
                $"خطأ فادح أثناء تشغيل التطبيق:\n{ex.Message}",
                "خطأ",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            Log.Information("=== Application Shutting Down ===");
            try { provider?.GetService<PoseServerManager>()?.StopServer(); } catch { }
            (provider as IDisposable)?.Dispose();
            Log.CloseAndFlush();
        }
    }

    // ══════════════════════════════════════════════════════════════
    //  بناء IConfiguration
    // ══════════════════════════════════════════════════════════════
    private static IConfiguration BuildConfiguration()
    {
        var baseDir = AppDomain.CurrentDomain.BaseDirectory;

        // البحث عن appsettings.json في مجلد البناء أو مجلد المشروع
        var srcDir = FindSourceDirectory();

        var builder = new ConfigurationBuilder()
            .SetBasePath(baseDir);

        // appsettings.json من مجلد البناء
        builder.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

        // appsettings.json من مجلد المشروع (وقت التطوير)
        if (srcDir != null && srcDir != baseDir)
            builder.AddJsonFile(Path.Combine(srcDir, "appsettings.json"), optional: true, reloadOnChange: true);

        // appsettings.user.json — تخصيص المستخدم (يُلغي appsettings.json)
        builder.AddJsonFile("appsettings.user.json", optional: true, reloadOnChange: true);

        if (srcDir != null && srcDir != baseDir)
            builder.AddJsonFile(Path.Combine(srcDir, "appsettings.user.json"), optional: true, reloadOnChange: true);

        // متغيرات البيئة (أعلى أولوية)
        builder.AddEnvironmentVariables("MOTION_");

        return builder.Build();
    }

    private static string? FindSourceDirectory()
    {
        var dir = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
        while (dir != null)
        {
            var candidate = Path.Combine(dir.FullName, "src", "SportMotionAnalysis");
            if (Directory.Exists(candidate))
                return candidate;
            var candidate2 = Path.Combine(dir.FullName, "SportMotionAnalysis");
            if (Directory.Exists(candidate2) && File.Exists(Path.Combine(candidate2, "appsettings.json")))
                return candidate2;
            dir = dir.Parent;
        }
        return null;
    }

    private static string ResolvePythonServerDirectory()
    {
        var dir = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
        while (dir != null)
        {
            var srcPythonServer = Path.Combine(dir.FullName, "src", "python_server");
            if (Directory.Exists(srcPythonServer)) return srcPythonServer;
            var pythonServer = Path.Combine(dir.FullName, "python_server");
            if (Directory.Exists(pythonServer)) return pythonServer;
            dir = dir.Parent;
        }
        return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "python_server");
    }

    // ══════════════════════════════════════════════════════════════
    //  إعداد DI Container
    // ══════════════════════════════════════════════════════════════
    private static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        // ── IConfiguration نفسها متاحة في DI ──
        services.AddSingleton<IConfiguration>(configuration);

        // ── تسجيل جميع أقسام appsettings.json كـ IOptions<T> ──
        services.AddMotionAnalysisConfiguration(configuration);

        // ── Database ──
        var dbConfig = configuration.GetSection(DatabaseConfig.SectionName).Get<DatabaseConfig>()
                       ?? new DatabaseConfig();

        services.AddDbContext<AppDbContext>(opts =>
            opts.UseSqlServer(dbConfig.ConnectionString, sqlOpts => sqlOpts.CommandTimeout(dbConfig.CommandTimeout))
                .EnableSensitiveDataLogging(dbConfig.EnableSensitiveDataLogging)
                .ConfigureWarnings(w => w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning)));

        // ── Repositories ──
        services.AddScoped<AthleteRepository>();
        services.AddScoped<SessionRepository>();
        services.AddScoped<JointAngleRepository>();
        services.AddScoped<UserRepository>();
        services.AddScoped<CalibrationRepository>();
        services.AddScoped<AppSettingRepository>();

        // ── HTTP Client للتواصل مع Python Server ──
        services.AddHttpClient("PoseServer", (sp, client) =>
        {
            var pythonCfg = sp.GetRequiredService<IOptions<PythonServerConfig>>().Value;
            client.BaseAddress = new Uri(pythonCfg.Url);
            client.Timeout     = TimeSpan.FromSeconds(pythonCfg.StartupTimeoutSeconds);
        });

        // ── Services ──
        services.AddScoped<IAuthService, AuthService>();

        // ── Configuration Services ──
        services.AddSingleton<AppRuntimeSettings>();
        services.AddSingleton<PoseServerManager>();
        services.AddSingleton<ConfigurationHotReloadService>();
        services.AddScoped<IPoseDetector, HttpPoseDetector>();

        // ── Phase 5 — Reports & Export ──
        services.AddScoped<ICalibrationService, CalibrationService>();
        services.AddScoped<ReportBuilderService>();
        services.AddSingleton<PdfReportService>();
        services.AddScoped<ExcelExportService>();

        // ── Forms ──
        services.AddTransient<LoginForm>();
        services.AddTransient<MainForm>();
        services.AddTransient<AnalysisForm>();
        services.AddTransient<VideoAnalysisForm>();
        services.AddTransient<CalibrationForm>();
        services.AddTransient<DashboardForm>();
        services.AddTransient<ReportsForm>();
        services.AddTransient<AthleteForm>();
        services.AddTransient<SettingsForm>();

        Log.Information("DI services configured successfully (with appsettings.json).");
    }

    // ══════════════════════════════════════════════════════════════
    //  تهيئة قاعدة البيانات
    // ══════════════════════════════════════════════════════════════
    private static void InitializeDatabase(AppDbContext db)
    {
        try
        {
            Log.Information("Initializing database...");
            db.Database.Migrate();
            Log.Information("Database initialized: {CS}", db.Database.GetConnectionString());
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Database initialization failed");
            throw;
        }
    }

    // ══════════════════════════════════════════════════════════════
    //  Exception Handlers
    // ══════════════════════════════════════════════════════════════
    private static void OnThreadException(object sender, ThreadExceptionEventArgs e)
    {
        Log.Error(e.Exception, "Unhandled UI thread exception");
        MessageBox.Show(
            $"خطأ غير متوقع:\n{e.Exception.Message}",
            "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    private static void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        if (e.ExceptionObject is Exception ex)
            Log.Fatal(ex, "Unhandled domain exception");
    }
}
