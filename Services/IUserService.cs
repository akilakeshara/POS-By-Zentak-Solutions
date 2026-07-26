using PosApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PosApp.Services;

public interface IUserService
{
    Task<User?> AuthenticateAsync(string username, string password);
    User? CurrentUser { get; }
    
    Task<IEnumerable<User>> GetAllUsersAsync();
    Task AddUserAsync(User user);
    Task DeleteUserAsync(int id);
}
