using SSDP.Database.Models;

namespace SSDP.Database.Interfaces;

public interface ITransactionRepository
{
    Task<int> InsertTransactionDetailAsync(CategorySubmissionRequestTransaction transactionDetail);
    Task UpdateTransactionDetailAsync(CategorySubmissionRequestTransaction transactionDetail);
    Task DeleteTransactionDetailAsync(int transactionId);
    Task<IEnumerable<CategorySubmissionRequestTransaction>> GetPendingTransactionsAsync(int status);
    Task UpdateTransactionStatusAsync(int id, int status);
    Task<IEnumerable<CategorySubmissionRequestTransaction>> GetTransactionsByProcessIdAsync(int processId);
    Task<List<CategorySubmissionRequestTransaction>> GetSubmittedTrascationdetailsAsync();
}
