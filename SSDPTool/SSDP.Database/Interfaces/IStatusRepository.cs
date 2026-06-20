using SSDP.Database.Models;

namespace SSDP.Database.Interfaces;

public interface IStatusRepository
{
    Task<int> GetApprovedStatus(string description);
    Task<int> InsertStatusAsync(CategorySubmissionRequestStatusMaster status);
    Task UpdateStatusAsync(CategorySubmissionRequestStatusMaster status);
    Task DeleteStatusAsync(int statusId);
    Task<CategoryRequestExecutionMaster> GetZapIT_StatusStep(int statusID);
}
