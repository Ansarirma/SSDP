using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SSDP.Database.Interfaces;
using SSDP.Database.Models;

namespace SSDP.Database.Repositories
{
    public class UserAuditRepository : IUserAuditRepository
    {
        private readonly SSDP_Context _context;
        public UserAuditRepository(SSDP_Context context)
        {
            _context = context;
        }
        public async Task<bool> AddUserAudit(UserLoginAudit audit)
        {
            _context.UserLoginAudits.Add(audit);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<UserLoginAudit> GetLatestAudit(int userID)
        {
            int AuditID = await _context.UserLoginAudits.Where(x => x.UserId == userID && x.LogoutTime != null).MaxAsync(x => x.AuditId);
#pragma warning disable CS8603 // Possible null reference return.
            return await _context.UserLoginAudits.FindAsync(AuditID)!;
#pragma warning restore CS8603 // Possible null reference return.
        }

        public async Task<bool> UpdateUserAudit(UserLoginAudit audit)
        {
            var Audit = await _context.UserLoginAudits.FindAsync(audit.AuditId)!;
            if (Audit != null)
            {
                Audit.LogoutTime = audit.LogoutTime;
                Audit.ModifiedDate = audit.ModifiedDate;
                Audit.ModifiedBy = audit.ModifiedBy;
                _context.UserLoginAudits.Update(Audit);
                await _context.SaveChangesAsync();
            }
            return true;
        }
    }
}
