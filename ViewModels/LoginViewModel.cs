using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PosApp.Services;
using PosApp.Views;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia;
using Microsoft.Extensions.DependencyInjection;

namespace PosApp.ViewModels;

public partial class LoginViewModel : ViewModelBase
{
    private readonly IUserService? _userService;

    [ObservableProperty]
    public partial string Username { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Password { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string ErrorMessage { get; set; } = string.Empty;
    
    [ObservableProperty]
    public partial bool IsLoading { get; set; } = false;

    public LoginViewModel(IUserService userService)
    {
        _userService = userService;
    }

    public LoginViewModel() { }

    [RelayCommand]
    private async Task LoginAsync(Window currentWindow)
    {
        if (_userService == null) return;
        
        IsLoading = true;
        ErrorMessage = string.Empty;

        var user = await _userService.AuthenticateAsync(Username, Password);
        
        if (user != null)
        {
            // Successfully logged in
            // Open MainWindow and close LoginWindow
            var mainWindow = new MainWindow
            {
                DataContext = App.Services?.GetRequiredService<MainViewModel>()
            };
            if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                desktop.MainWindow = mainWindow;
                mainWindow.Show();
                currentWindow.Close();
            }
        }
        else
        {
            ErrorMessage = "Invalid username or password";
            Password = string.Empty;
        }
        
        IsLoading = false;
    }
}
