using Microsoft.Extensions.Configuration;
using Serilog;
using System.Text.Json;

namespace SportMotionAnalysis.Core.Configuration;

/// <summary>
/// يراقب appsettings.user.json ويُطلق حدث عند تغييره.
/// يُمكّن تعديل الإعدادات بدون إعادة تشغيل التطبيق (Hot-Reload).
/// يُسجَّل كـ Singleton في DI.
/// </summary>
public sealed class ConfigurationHotReloadService : IDisposable
{
    private readonly string _userSettingsPath;
    private FileSystemWatcher? _watcher;
    private bool _isDisposed;

    // ── الحدث الذي يُطلق عند تغيير أي إعداد ──
    public event EventHandler<ConfigurationChangedEventArgs>? ConfigurationChanged;

    public ConfigurationHotReloadService()
    {
        // المسار النسبي لـ appsettings.user.json بجانب الـ EXE
        _userSettingsPath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "appsettings.user.json");

        InitializeWatcher();
    }

    private void InitializeWatcher()
    {
        var dir = Path.GetDirectoryName(_userSettingsPath);
        if (dir == null || !Directory.Exists(dir)) return;

        _watcher = new FileSystemWatcher(dir)
        {
            Filter            = "appsettings.user.json",
            NotifyFilter      = NotifyFilters.LastWrite | NotifyFilters.Size,
            EnableRaisingEvents = true
        };

        // نستخدم Changed مع debounce لتجنب إطلاق الحدث مرتين متتاليتين
        _watcher.Changed += OnFileChanged;
        Log.Information("[HotReload] Watching {Path} for changes.", _userSettingsPath);
    }

    private DateTime _lastFired = DateTime.MinValue;
    private void OnFileChanged(object sender, FileSystemEventArgs e)
    {
        // Debounce: تجاهل الأحداث المتكررة خلال 500ms
        var now = DateTime.UtcNow;
        if ((now - _lastFired).TotalMilliseconds < 500) return;
        _lastFired = now;

        try
        {
            // انتظر قليلاً ليُغلق المحرر الملف
            Thread.Sleep(150);
            var json = File.ReadAllText(_userSettingsPath);
            var data = JsonDocument.Parse(json);
            Log.Information("[HotReload] appsettings.user.json reloaded.");
            ConfigurationChanged?.Invoke(this, new ConfigurationChangedEventArgs(data));
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "[HotReload] Failed to read appsettings.user.json.");
        }
    }

    /// <summary>
    /// يحفظ التغييرات في appsettings.user.json مع دمجها بالقيم الموجودة.
    /// يُستدعى من SettingsForm عند الحفظ.
    /// </summary>
    public async Task SaveUserSettingsAsync(Dictionary<string, object> sectionValues)
    {
        try
        {
            // قراءة الملف الحالي إن وجد
            Dictionary<string, JsonElement>? existing = null;
            if (File.Exists(_userSettingsPath))
            {
                var existingJson = await File.ReadAllTextAsync(_userSettingsPath);
                try
                {
                    using var doc = JsonDocument.Parse(existingJson);
                    existing = doc.RootElement.EnumerateObject()
                        .ToDictionary(p => p.Name, p => p.Value.Clone());
                }
                catch { /* ملف تالف — نبدأ من الصفر */ }
            }

            // دمج القيم الجديدة مع القيم الموجودة
            var merged = new Dictionary<string, object>();
            if (existing != null)
                foreach (var kv in existing)
                    merged[kv.Key] = kv.Value;

            foreach (var kv in sectionValues)
                merged[kv.Key] = kv.Value;

            // حذف التعليق إن وُجد (لا يمكن تسلسله)
            merged.Remove("_comment");

            var options = new JsonSerializerOptions
            {
                WriteIndented           = true,
                PropertyNamingPolicy    = null
            };
            var output = JsonSerializer.Serialize(merged, options);
            await File.WriteAllTextAsync(_userSettingsPath, output);
            Log.Information("[HotReload] appsettings.user.json saved successfully.");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "[HotReload] Failed to save appsettings.user.json.");
            throw;
        }
    }

    public void Dispose()
    {
        if (!_isDisposed)
        {
            _isDisposed = true;
            _watcher?.Dispose();
        }
    }
}

/// <summary>
/// بيانات حدث تغيير الإعدادات — يحتوي على الملف المُحلَّل
/// </summary>
public class ConfigurationChangedEventArgs : EventArgs
{
    public JsonDocument Document { get; }
    public ConfigurationChangedEventArgs(JsonDocument doc) => Document = doc;
}
