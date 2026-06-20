using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using SSDP.Database.Interfaces;
using SSDP.Database.Models;

namespace SSDP.Database.Repositories;

public class ProcessRepository : IProcessRepository
{
    private readonly SSDP_Context _context;

    public ProcessRepository(SSDP_Context context)
    {
        _context = context;
    }

    public async Task<Guid> InsertProcessDetailsAsync(CategorySubmissionRequest categorySubmissionRequest)
    {
        _context.CategorySubmissionRequests.Add(categorySubmissionRequest);
        await _context.SaveChangesAsync();
        return categorySubmissionRequest.RequestId;
    }

    public async Task UpdateProcessDetailsAsync(int RequestId)
    {
        var process = await _context.CategorySubmissionRequests.FindAsync(RequestId);
        if (process != null)
        {
            _context.CategorySubmissionRequests.Update(process);
            await _context.SaveChangesAsync();
        }
    }

    public async Task DeleteProcessDetailsAsync(int RequestId)
    {
        var process = await _context.CategorySubmissionRequests.FindAsync(RequestId);
        if (process != null)
        {
            _context.CategorySubmissionRequests.Remove(process);
            await _context.SaveChangesAsync();
        }
    }
}
