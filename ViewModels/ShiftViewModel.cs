using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PosApp.Models;
using PosApp.Services;
using System.Threading.Tasks;

namespace PosApp.ViewModels;

public partial class ShiftViewModel : ViewModelBase
{
    private readonly IShiftService? _shiftService;
    private readonly IUserService? _userService;

    [ObservableProperty]
    public partial Shift? ActiveShift { get; set; }

    [ObservableProperty]
    public partial bool HasActiveShift { get; set; } = false;

    [ObservableProperty]
    public partial decimal OpeningFloat { get; set; } = 0m;

    [ObservableProperty]
    public partial decimal ActualCashAmount { get; set; } = 0m;

    [ObservableProperty]
    public partial decimal TransactionAmount { get; set; } = 0m;

    [ObservableProperty]
    public partial string TransactionReason { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string TransactionType { get; set; } = "Pay Out";

    [ObservableProperty]
    public partial string ErrorMessage { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string SuccessMessage { get; set; } = string.Empty;

    public ShiftViewModel(IShiftService shiftService, IUserService userService)
    {
        _shiftService = shiftService;
        _userService = userService;
        _ = LoadActiveShiftAsync();
    }

    public ShiftViewModel() { }

    private async Task LoadActiveShiftAsync()
    {
        if (_shiftService == null || _userService?.CurrentUser == null) return;

        ActiveShift = await _shiftService.GetActiveShiftAsync(_userService.CurrentUser.Id);
        HasActiveShift = ActiveShift != null;
    }

    [RelayCommand]
    private async Task OpenShiftAsync()
    {
        if (_shiftService == null || _userService?.CurrentUser == null) return;

        try
        {
            ActiveShift = await _shiftService.OpenShiftAsync(_userService.CurrentUser.Id, OpeningFloat);
            HasActiveShift = true;
            ErrorMessage = string.Empty;
        }
        catch (System.Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    [RelayCommand]
    private async Task SubmitTransactionAsync()
    {
        if (_shiftService == null || ActiveShift == null || TransactionAmount <= 0) return;

        try
        {
            await _shiftService.AddCashTransactionAsync(ActiveShift.Id, TransactionType, TransactionAmount, TransactionReason);
            SuccessMessage = $"Successfully recorded {TransactionType} of {TransactionAmount:C}";
            TransactionAmount = 0;
            TransactionReason = string.Empty;
        }
        catch (System.Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    [RelayCommand]
    private async Task CloseShiftAsync()
    {
        if (_shiftService == null || ActiveShift == null) return;

        try
        {
            await _shiftService.CloseShiftAsync(ActiveShift.Id, ActualCashAmount);
            SuccessMessage = "Shift closed successfully. Z-Report generated.";
            await LoadActiveShiftAsync(); // Will set HasActiveShift to false
        }
        catch (System.Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }
}
