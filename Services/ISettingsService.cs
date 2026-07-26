using PosApp.Models;
using System.Threading.Tasks;

namespace PosApp.Services;

public interface ISettingsService
{
    Task<AppConfig> LoadSettingsAsync();
    Task SaveSettingsAsync(AppConfig config);
}
