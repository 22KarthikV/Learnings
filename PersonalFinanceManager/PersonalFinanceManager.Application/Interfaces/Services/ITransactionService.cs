using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PersonalFinanceManager.Application.DTOs;

namespace PersonalFinanceManager.Application.Interfaces.Services
{
    public interface ITransactionService
    {
        Task<TransactionDto> GetTransactionByIdAsync(Guid id);
        Task<IEnumerable<TransactionDto>> GetTransactionsForUserAsync(Guid userId);
        Task<IEnumerable<TransactionDto>> GetTransactionsForUserByDateRangeAsync(Guid userId, DateTime startDate, DateTime endDate);
        Task<TransactionDto> CreateTransactionAsync(TransactionDto transactionDto);
        Task UpdateTransactionAsync(TransactionDto transactionDto);
        Task DeleteTransactionAsync(Guid id);
        Task<bool> HasTransactionsForAccountAsync(Guid accountId);
    }
}