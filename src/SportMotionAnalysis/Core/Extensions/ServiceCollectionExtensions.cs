using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SportMotionAnalysis.Core.Configuration;

namespace SportMotionAnalysis.Core.Extensions;

/// <summary>
/// Extension methods لتسجيل نظام الإعدادات في DI Container.
/// يُستدعى مرة واحدة من Program.cs
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// يسجّل جميع أقسام appsettings.json كـ IOptions<T> في DI Container.
    /// الاستخدام: services.AddMotionAnalysisConfiguration(configuration);
    /// </summary>
    public static IServiceCollection AddMotionAnalysisConfiguration(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<PythonServerConfig>(
            configuration.GetSection(PythonServerConfig.SectionName));

        services.Configure<CameraConfig>(
            configuration.GetSection(CameraConfig.SectionName));

        services.Configure<AnalysisConfig>(
            configuration.GetSection(AnalysisConfig.SectionName));

        services.Configure<DatabaseConfig>(
            configuration.GetSection(DatabaseConfig.SectionName));

        services.Configure<ReportsConfig>(
            configuration.GetSection(ReportsConfig.SectionName));

        services.Configure<UiConfig>(
            configuration.GetSection(UiConfig.SectionName));

        services.Configure<CalibrationConfig>(
            configuration.GetSection(CalibrationConfig.SectionName));

        services.Configure<PerformanceConfig>(
            configuration.GetSection(PerformanceConfig.SectionName));

        return services;
    }
}
