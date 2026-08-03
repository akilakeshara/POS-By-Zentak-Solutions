using PosApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PosApp.Services;

public interface IShiftService
{
    Task<Shift> OpenShiftAsync(int userId, decimal openingFloat);
    Task CloseShiftAsync(int shiftId, decimal actualCash);
    Task<Shift?> GetActiveShiftAsync(int userId);
    Task<IEnumerable<Shift>> GetAllShiftsAsync();
    Task AddCashTransactionAsync(int shiftId, string type, decimal amount, string reason);
    Task<IEnumerable<CashTransaction>> GetTransactionsForShiftAsync(int shiftId);
}
