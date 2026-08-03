using PosApp.Models;
using System.Threading.Tasks;

namespace PosApp.Services;

public interface IHardwareService
{
    Task PrintReceiptAsync(Order order, AppConfig config);
    Task OpenCashDrawerAsync(AppConfig config);
}
