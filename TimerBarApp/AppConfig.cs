using System;
using System.IO;
using System.Text.Json;

namespace TimerBarApp;

internal sealed class AppConfig
{
    public bool AlwaysOnTop { get; set; } = true;
    public int LastHours { get; set; }
    public int LastMinutes { get; set; }
    public int LastSeconds { get; set; }

    public static string ConfigPath => Path.Combine(AppContext.BaseDirectory, "config.json");

    public static AppConfig Load()
    {
        if (!File.Exists(ConfigPath))
        {
            return new AppConfig();
        }

        try
        {
            var json = File.ReadAllText(ConfigPath);
            return JsonSerializer.Deserialize<AppConfig>(json) ?? new AppConfig();
        }
        catch
        {
            return new AppConfig();
        }
    }

    public void Save()
    {
        var json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(ConfigPath, json);
    }
}
