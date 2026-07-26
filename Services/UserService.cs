using Microsoft.EntityFrameworkCore;
using PosApp.Data;
using PosApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PosApp.Services;

public class UserService : IUserService
{
    private readonly ApplicationDbContext _context;
    
    public User? CurrentUser { get; private set; }

    public UserService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<User?> AuthenticateAsync(string username, string password)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
        
        // In a real app, hash the incoming password and compare. Here we just compare directly.
        if (user != null && user.PasswordHash == password)
        {
            CurrentUser = user;
            return user;
        }
        
        return null;
    }

    public async Task<IEnumerable<User>> GetAllUsersAsync()
    {
        return await _context.Users.ToListAsync();
    }

    public async Task AddUserAsync(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteUserAsync(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user != null)
        {
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }
    }
}
