using Microsoft.EntityFrameworkCore;
using SSDP.Database.Interfaces;
using SSDP.Database.Models;

namespace SSDP.Database.Repositories;

public class RoleRepository : IRoleRepository
{
    private readonly SSDP_Context _context;

    public RoleRepository(SSDP_Context context)
    {
        _context = context;
    }

    public async Task<int> InsertRoleAsync(RoleMaster role)
    {
        _context.RoleMasters.Add(role);
        await _context.SaveChangesAsync();
        return role.RoleId;
    }

    public async Task UpdateRoleAsync(RoleMaster role)
    {
        _context.RoleMasters.Update(role);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteRoleAsync(int roleId)
    {
        var role = await _context.RoleMasters.FindAsync(roleId);
        if (role != null)
        {
            role.IsActive = false;
            _context.RoleMasters.Update(role);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<RoleMaster?> GetRoleByIdAsync(int roleId)
    {
        return await _context.RoleMasters.FindAsync(roleId);
    }

    public async Task<IEnumerable<RoleMaster>> GetAllRolesAsync()
    {
        return await _context.RoleMasters.Where(x => x.IsActive! == true).ToListAsync();
    }

    public async Task<IEnumerable<RoleMaster>> GetRolebyUsers(string userName)
    {
        return await (from user in _context.Users
                      join role in _context.RoleMasters.Where(x => x.IsActive == true) on user.UserId equals role.RoleId
                      join userRole in _context.UserRoles on user.UserId equals userRole.UserId
                      where user.UserName.ToUpper()== userName.ToUpper()
                      select role).ToListAsync();


    }
}
