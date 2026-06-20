using Microsoft.EntityFrameworkCore;
using SSDP.Database.Interfaces;
using SSDP.Database.Models;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSDP.Database.Repositories
{
    public class StatusRepository : IStatusRepository
    {
        private readonly SSDP_Context _context;
        public StatusRepository(SSDP_Context context)
        {
            _context = context;
        }
        public async Task<int> GetApprovedStatus(string description)
        {
            return await _context.CategorySubmissionRequestStatusMasters
                 .Where(x => x.StatusName!.Equals(description, StringComparison.OrdinalIgnoreCase))
                 .Select(x => x.StatusId).SingleOrDefaultAsync();
        }

        public async Task<int> InsertStatusAsync(CategorySubmissionRequestStatusMaster status)
        {
            _context.CategorySubmissionRequestStatusMasters.Add(status);
            await _context.SaveChangesAsync();
            return status.StatusId;
        }

        public async Task UpdateStatusAsync(CategorySubmissionRequestStatusMaster status)
        {
            _context.CategorySubmissionRequestStatusMasters.Update(status);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteStatusAsync(int statusId)
        {
            var status = await _context.CategorySubmissionRequestStatusMasters.FindAsync(statusId);
            if (status != null)
            {
                _context.CategorySubmissionRequestStatusMasters.Remove(status);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<CategoryRequestExecutionMaster> GetZapIT_StatusStep(int statusID)
        {
#pragma warning disable CS8603 // Possible null reference return.
            return await (from StatusSteps in _context.CategorySubmissionRequestStatusMasters
                          join Statuses in _context.CategoryRequestExecutionMasters on StatusSteps.StatusId equals Statuses.StatusId
                          where Statuses.StatusId == statusID
                          select Statuses
                          ).FirstOrDefaultAsync();
#pragma warning restore CS8603 // Possible null reference return.
        }
    }
}
