using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PersonalFinanceManager.Domain.Entities;

namespace PersonalFinanceManager.Domain.Interfaces.Repositories
{
    public interface ITransactionRepository
    {
        Task<Transaction> GetByIdAsync(Guid id);
        Task<IEnumerable<Transaction>> GetAllForUserAsync(Guid userId);
        Task<IEnumerable<Transaction>> GetForUserByDateRangeAsync(Guid userId, DateTime startDate, DateTime endDate);
        Task AddAsync(Transaction transaction);
        Task UpdateAsync(Transaction transaction);
        Task DeleteAsync(Guid id);

        Task<bool> HasTransactionsForAccountAsync(Guid accountId);
    } 
        
}