using SSDP.Database.Models;

namespace SSDP.Database.Interfaces;

public interface IRoleRepository
{
    Task<int> InsertRoleAsync(RoleMaster role);
    Task UpdateRoleAsync(RoleMaster role);
    Task DeleteRoleAsync(int roleId);
    Task<RoleMaster?> GetRoleByIdAsync(int roleId);
    Task<IEnumerable<RoleMaster>> GetAllRolesAsync();
    Task<IEnumerable<RoleMaster>> GetRolebyUsers(string userName);
}
