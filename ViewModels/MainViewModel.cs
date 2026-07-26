using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.DependencyInjection;
using PosApp.Services;
using System;

namespace PosApp.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly INavigationService _navigationService;

    [ObservableProperty]
    public partial ViewModelBase? CurrentPage { get; set; }

    [ObservableProperty]
    public partial bool IsAdmin { get; set; } = false;

    public MainViewModel(INavigationService navigationService, IUserService userService)
    {
        _navigationService = navigationService;
        _navigationService.Navigated += OnNavigated;

        IsAdmin = userService.CurrentUser?.Role == "Admin";

        // Default to Dashboard View on start
        _navigationService.NavigateTo<DashboardViewModel>();
    }

    private void OnNavigated(Type viewModelType)
    {
        CurrentPage = (ViewModelBase?)App.Services?.GetRequiredService(viewModelType);
    }
}
