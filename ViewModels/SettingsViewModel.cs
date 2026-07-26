using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PosApp.Models;
using PosApp.Services;
using System.Threading.Tasks;

namespace PosApp.ViewModels;

public partial class SettingsViewModel : ViewModelBase
{
    private readonly ISettingsService? _settingsService;

    [ObservableProperty]
    public partial AppConfig Config { get; set; } = new();

    [ObservableProperty]
    public partial string StatusMessage { get; set; } = string.Empty;

    public SettingsViewModel(ISettingsService settingsService)
    {
        _settingsService = settingsService;
        _ = LoadSettingsAsync();
    }

    public SettingsViewModel() { }

    private async Task LoadSettingsAsync()
    {
        if (_settingsService == null) return;
        Config = await _settingsService.LoadSettingsAsync();
    }

    [RelayCommand]
    private async Task SaveSettingsAsync()
    {
        if (_settingsService == null) return;

        await _settingsService.SaveSettingsAsync(Config);
        StatusMessage = "Settings saved successfully!";
        
        // Hide the status message after 3 seconds
        _ = Task.Delay(3000).ContinueWith(_ => StatusMessage = string.Empty, TaskScheduler.FromCurrentSynchronizationContext());
    }

    [RelayCommand]
    private async Task BackupDatabaseAsync(Avalonia.Controls.Control parentControl)
    {
        if (parentControl == null) return;

        var topLevel = Avalonia.Controls.TopLevel.GetTopLevel(parentControl);
        if (topLevel == null) return;

        var file = await topLevel.StorageProvider.SaveFilePickerAsync(new Avalonia.Platform.Storage.FilePickerSaveOptions
        {
            Title = "Backup Database",
            DefaultExtension = "db",
            SuggestedFileName = $"posapp_backup_{System.DateTime.Now:yyyyMMdd_HHmm}.db",
            FileTypeChoices = new[] { new Avalonia.Platform.Storage.FilePickerFileType("Database File") { Patterns = new[] { "*.db" } } }
        });

        if (file != null)
        {
            var dbPath = System.IO.Path.Join(System.Environment.GetFolderPath(System.Environment.SpecialFolder.LocalApplicationData), "posapp.db");
            if (System.IO.File.Exists(dbPath))
            {
                var destinationPath = file.Path.LocalPath;
                System.IO.File.Copy(dbPath, destinationPath, true);
                StatusMessage = "Database backed up successfully!";
                _ = Task.Delay(3000).ContinueWith(_ => StatusMessage = string.Empty, TaskScheduler.FromCurrentSynchronizationContext());
            }
        }
    }

    [RelayCommand]
    private async Task RestoreDatabaseAsync(Avalonia.Controls.Control parentControl)
    {
        if (parentControl == null) return;

        var topLevel = Avalonia.Controls.TopLevel.GetTopLevel(parentControl);
        if (topLevel == null) return;

        var files = await topLevel.StorageProvider.OpenFilePickerAsync(new Avalonia.Platform.Storage.FilePickerOpenOptions
        {
            Title = "Restore Database Backup",
            AllowMultiple = false,
            FileTypeFilter = new[] { new Avalonia.Platform.Storage.FilePickerFileType("Database File") { Patterns = new[] { "*.db" } } }
        });

        if (files != null && files.Count > 0)
        {
            var sourcePath = files[0].Path.LocalPath;
            var dbPath = System.IO.Path.Join(System.Environment.GetFolderPath(System.Environment.SpecialFolder.LocalApplicationData), "posapp.db");
            
            try
            {
                System.IO.File.Copy(sourcePath, dbPath, true);
                StatusMessage = "Database restored successfully! Please restart the application.";
            }
            catch (System.Exception ex)
            {
                StatusMessage = $"Restore failed: {ex.Message}";
            }
            
            _ = Task.Delay(5000).ContinueWith(_ => StatusMessage = string.Empty, TaskScheduler.FromCurrentSynchronizationContext());
        }
    }
}
