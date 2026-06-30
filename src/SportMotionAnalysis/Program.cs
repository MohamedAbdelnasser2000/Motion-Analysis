using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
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
    /// يُهيئ: Logging + DI Container + DB + Language + UI
    /// </summary>
    [STAThread]
    static void Main()
    {
        // إعدادات Windows Forms يجب أن تكون أول سطر لتجنب انهيار ScaleHelper
        ApplicationConfiguration.Initialize();

        // ---- 1. إعداد Serilog ----
        var logPath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "logs", "app_.log");
        Directory.CreateDirectory(Path.GetDirectoryName(logPath)!);

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .WriteTo.File(
                logPath,
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 14,
                outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
            .WriteTo.Console(
                outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
            .CreateLogger();

        Log.Information("=== Sport Motion Analysis System Starting ===");

        ServiceCollection? services = null;
        try
        {
            // ---- 2. إعداد DI Container ----
            services = new ServiceCollection();
            ConfigureServices(services);
            var provider = services.BuildServiceProvider();

            // ---- 3. تهيئة قاعدة البيانات ----
            using (var scope = provider.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                InitializeDatabase(db);
            }

            // ---- 4. تحميل الإعدادات واللغة ----
            using (var scope = provider.CreateScope())
            {
                var settingRepo = scope.ServiceProvider
                    .GetRequiredService<AppSettingRepository>();
                var lang = settingRepo.GetValueAsync(AppSetting.Keys.Language)
                    .GetAwaiter().GetResult() ?? "ar";
                LocalizationManager.Initialize(lang);
                Log.Information("Language initialized: {Lang}", lang);
            }

            // ---- 4.5 تشغيل سيرفر Python في الخلفية ----
            var serverManager = provider.GetRequiredService<PoseServerManager>();
            serverManager.StartServer();

            // ---- 5. إعدادات Windows Forms ----
            // تم نقل ApplicationConfiguration.Initialize() إلى أعلى الدالة

            // Global exception handler
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += OnThreadException;
            AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;

            // ---- 6. تشغيل التطبيق ----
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
            
            // إغلاق سيرفر Python
            try
            {
                var serverManager = services?.BuildServiceProvider()?.GetService<PoseServerManager>();
                serverManager?.StopServer();
            }
            catch { }

            Log.CloseAndFlush();
        }
    }

    // ==================== DI Configuration ====================
    private static void ConfigureServices(IServiceCollection services)
    {
        // Database
        var dbFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "SportMotionAnalysis");
        Directory.CreateDirectory(dbFolder);
        var dbPath = Path.Combine(dbFolder, "sport_motion.db");

        services.AddDbContext<AppDbContext>(opts =>
            opts.UseSqlite($"Data Source={dbPath}")
                .EnableSensitiveDataLogging(false));

        // Repositories
        services.AddScoped<AthleteRepository>();
        services.AddScoped<SessionRepository>();
        services.AddScoped<JointAngleRepository>();
        services.AddScoped<UserRepository>();
        services.AddScoped<CalibrationRepository>();
        services.AddScoped<AppSettingRepository>();

        // HTTP Client (للتواصل مع Python Server — سيُستخدم في المرحلة 3)
        services.AddHttpClient("PoseServer", client =>
        {
            client.BaseAddress = new Uri("http://localhost:5000");
            client.Timeout     = TimeSpan.FromSeconds(5);
        });

        // Services & Forms (Phase 3 & 4)
        services.AddScoped<IAuthService, AuthService>();
        services.AddTransient<LoginForm>();
        services.AddTransient<MainForm>();
        services.AddTransient<AnalysisForm>();
        services.AddTransient<VideoAnalysisForm>();
        services.AddTransient<CalibrationForm>();
        services.AddTransient<DashboardForm>();

        // Phase 5 — Reports & Export
        services.AddScoped<ReportBuilderService>();
        services.AddSingleton<PdfReportService>();
        services.AddScoped<ExcelExportService>();
        services.AddTransient<ReportsForm>();
        services.AddTransient<AthleteForm>();

        // Phase 6 — AI Server & Integration
        services.AddSingleton<PoseServerManager>();
        services.AddScoped<IPoseDetector, HttpPoseDetector>();

        Log.Information("DI services configured successfully");
    }

    // ==================== Database Initialization ====================
    private static void InitializeDatabase(AppDbContext db)
    {
        try
        {
            Log.Information("Initializing database...");

            // تطبيق الـ Migrations تلقائياً
            db.Database.Migrate();

            Log.Information("Database initialized successfully at: {Path}",
                db.Database.GetConnectionString());
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Database initialization failed");
            throw;
        }
    }

    // ==================== Exception Handlers ====================
    private static void OnThreadException(object sender, ThreadExceptionEventArgs e)
    {
        Log.Error(e.Exception, "Unhandled UI thread exception");
        MessageBox.Show(
            $"خطأ غير متوقع:\n{e.Exception.Message}",
            "خطأ",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }

    private static void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        if (e.ExceptionObject is Exception ex)
            Log.Fatal(ex, "Unhandled domain exception");
    }
}