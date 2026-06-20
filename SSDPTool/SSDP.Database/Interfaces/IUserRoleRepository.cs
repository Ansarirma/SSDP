using SSDP.Database.Models;

namespace SSDP.Database.Interfaces;

public interface IUserRoleRepository
{
    Task<int> InsertUserRoleAsync(UserRole userRole);
    Task UpdateUserRoleAsync(UserRole userRole);
    Task DeleteUserRoleAsync(int userRoleId);
    Task<UserRole?> GetUserRoleByIdAsync(int userRoleId);
    Task<IEnumerable<UserRole>> GetUserRolesByUserIdAsync(string userName);
}
