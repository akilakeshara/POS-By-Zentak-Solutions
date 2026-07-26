using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PosApp.Models;
using PosApp.Services;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace PosApp.ViewModels;

public partial class StaffViewModel : ViewModelBase
{
    private readonly IUserService? _userService;

    [ObservableProperty]
    public partial string Title { get; set; } = "Staff Management";

    [ObservableProperty]
    public partial ObservableCollection<User> Users { get; set; } = new();

    [ObservableProperty]
    public partial User? SelectedUser { get; set; }

    [ObservableProperty]
    public partial string NewUsername { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string NewPassword { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string NewRole { get; set; } = "Cashier";

    public ObservableCollection<string> Roles { get; } = new() { "Admin", "Cashier" };

    public StaffViewModel(IUserService userService)
    {
        _userService = userService;
        _ = LoadUsersAsync();
    }

    public StaffViewModel() { }

    private async Task LoadUsersAsync()
    {
        if (_userService == null) return;
        var users = await _userService.GetAllUsersAsync();
        Users = new ObservableCollection<User>(users);
    }

    [RelayCommand]
    private async Task SaveUserAsync()
    {
        if (_userService == null || string.IsNullOrWhiteSpace(NewUsername) || string.IsNullOrWhiteSpace(NewPassword)) 
            return;

        var user = new User
        {
            Username = NewUsername,
            PasswordHash = NewPassword,
            Role = NewRole
        };

        await _userService.AddUserAsync(user);
        await LoadUsersAsync();
        
        ClearForm();
    }

    [RelayCommand]
    private async Task DeleteUserAsync()
    {
        if (_userService == null || SelectedUser == null) return;
        
        // Prevent deleting the main admin
        if (SelectedUser.Id == 1) return;

        await _userService.DeleteUserAsync(SelectedUser.Id);
        await LoadUsersAsync();
    }

    [RelayCommand]
    private void ClearForm()
    {
        NewUsername = string.Empty;
        NewPassword = string.Empty;
        NewRole = "Cashier";
        SelectedUser = null;
    }
}
