// PersonalFinanceManager.Domain/Interfaces/Repositories/IBudgetRepository.cs
using PersonalFinanceManager.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PersonalFinanceManager.Domain.Interfaces.Repositories
{
    public interface IBudgetRepository
    {
        Task<Budget> GetByIdAsync(Guid id);
        Task<IEnumerable<Budget>> GetAllForUserAsync(Guid userId);
        Task<IEnumerable<Budget>> GetActiveBudgetsForUserAsync(Guid userId, DateTime date);
        Task AddAsync(Budget budget);
        Task UpdateAsync(Budget budget);
        Task DeleteAsync(Guid id);
    }
}