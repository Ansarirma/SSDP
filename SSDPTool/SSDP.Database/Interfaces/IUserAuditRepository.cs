using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SSDP.Database.Models;

namespace SSDP.Database.Interfaces
{
    public interface IUserAuditRepository
    {
        Task<bool> AddUserAudit(UserLoginAudit audit);
        Task<bool> UpdateUserAudit(UserLoginAudit audit);
        Task<UserLoginAudit> GetLatestAudit(int userID);
    }
}
