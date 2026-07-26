using PosApp.Models;
using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

namespace PosApp.Services;

public class SettingsService : ISettingsService
{
    private readonly string _settingsFilePath;

    public SettingsService()
    {
        var folder = Environment.SpecialFolder.LocalApplicationData;
        var path = Environment.GetFolderPath(folder);
        var appPath = Path.Combine(path, "PosApp");
        
        if (!Directory.Exists(appPath))
        {
            Directory.CreateDirectory(appPath);
        }
        
        _settingsFilePath = Path.Combine(appPath, "appsettings.json");
    }

    public async Task<AppConfig> LoadSettingsAsync()
    {
        if (!File.Exists(_settingsFilePath))
        {
            return new AppConfig();
        }

        try
        {
            var json = await File.ReadAllTextAsync(_settingsFilePath);
            return JsonSerializer.Deserialize<AppConfig>(json) ?? new AppConfig();
        }
        catch
        {
            return new AppConfig();
        }
    }

    public async Task SaveSettingsAsync(AppConfig config)
    {
        var json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(_settingsFilePath, json);
    }
}
