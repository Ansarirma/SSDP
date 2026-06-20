using Microsoft.EntityFrameworkCore;
using System.Transactions;
using SSDP.Database.Interfaces;
using SSDP.Database.Models;
namespace SSDP.Database.Repositories;

public class TransactionRepository : ITransactionRepository
{
    private readonly SSDP_Context _context;
    private readonly IProcessRepository _processRepository;

    public TransactionRepository(SSDP_Context context, IProcessRepository processRepository)
    {
        _context = context;
        _processRepository = processRepository;
    }

    public async Task<int> InsertTransactionDetailAsync(CategorySubmissionRequestTransaction transactionDetail)
    {
        _context.CategorySubmissionRequestTransactions.Add(transactionDetail);
        await _context.SaveChangesAsync();
        return transactionDetail.RequestTransactionId;
    }

    public async Task UpdateTransactionDetailAsync(CategorySubmissionRequestTransaction transactionDetail)
    {
        _context.CategorySubmissionRequestTransactions.Update(transactionDetail);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteTransactionDetailAsync(int transactionId)
    {
        var transaction = await _context.CategorySubmissionRequestTransactions.FindAsync(transactionId);
        if (transaction != null)
        {
            _context.CategorySubmissionRequestTransactions.Remove(transaction);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<CategorySubmissionRequestTransaction>> GetPendingTransactionsAsync(int status)
    {
        return await _context.CategorySubmissionRequestTransactions
            .Where(t => t.StatusId == status)
            .ToListAsync();
    }


    public async Task UpdateTransactionStatusAsync(int id, int status)
    {
        var transaction = await _context.CategorySubmissionRequestTransactions.FindAsync(id);
        if (transaction != null)
        {
            transaction.StatusId = status;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<CategorySubmissionRequestTransaction>> GetTransactionsByProcessIdAsync(int processId)
    {
        return await _context.CategorySubmissionRequestTransactions
            .Where(t => t.RequestTransactionId == processId)
            .ToListAsync();
    }

    public async Task<List<CategorySubmissionRequestTransaction>> GetSubmittedTrascationdetailsAsync()
    {
        return await (from Trans in _context.CategorySubmissionRequestTransactions
                      join Stat in _context.CategorySubmissionRequestStatusMasters on Trans.StatusId equals Stat.StatusId
                      where Stat.StatusId == (int)ConstantValue.TransactionStatus.Submitted
                         && Trans.OriginalValue != string.Empty
                      select Trans).ToListAsync();
    }
}
