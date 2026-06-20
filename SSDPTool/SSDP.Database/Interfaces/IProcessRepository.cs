using SSDP.Database.Models;

namespace SSDP.Database.Interfaces;

public interface IProcessRepository
{
    Task<Guid> InsertProcessDetailsAsync(CategorySubmissionRequest categorySubmissionRequest);
    Task UpdateProcessDetailsAsync(int RequestId);
    Task DeleteProcessDetailsAsync(int RequestId);
}
