using Microsoft.EntityFrameworkCore;
using SSDP.Database.Interfaces;
using SSDP.Database.Models;

namespace SSDP.Database.Repositories;

public class UserRoleRepository : IUserRoleRepository
{
    private readonly SSDP_Context _context;

    public UserRoleRepository(SSDP_Context context)
    {
        _context = context;
    }

    public async Task<int> InsertUserRoleAsync(UserRole userRole)
    {
        _context.UserRoles.Add(userRole);
        await _context.SaveChangesAsync();
        return userRole.UserRoleId;
    }

    public async Task UpdateUserRoleAsync(UserRole userRole)
    {
        _context.UserRoles.Update(userRole);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteUserRoleAsync(int userRoleId)
    {
        var userRole = await _context.UserRoles.FindAsync(userRoleId);
        if (userRole != null)
        {
            _context.UserRoles.Remove(userRole);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<UserRole?> GetUserRoleByIdAsync(int userRoleId)
    {
        return await _context.UserRoles
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.UserRoleId == userRoleId);
    }

    public async Task<IEnumerable<UserRole>> GetUserRolesByUserIdAsync(string userName)
    {
        return await _context.UserRoles
            .Include(u => u.Role)
            .Include(u => u.Role)
            .Include(u => u.User)
            .Where(u => u.User.UserName == userName && u.User.IsActive == true)
            .ToListAsync();
    }

    
}
