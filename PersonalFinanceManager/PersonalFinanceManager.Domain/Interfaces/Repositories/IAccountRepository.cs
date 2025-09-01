using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PersonalFinanceManager.Domain.Entities;

namespace PersonalFinanceManager.Domain.Interfaces.Repositories
{
    public interface IAccountRepository
    {
        Task<Account> GetByIdAsync(Guid id);
        Task<IEnumerable<Account>> GetAllForUserAsync(Guid userId);
        Task AddAsync(Account account);
        Task UpdateAsync(Account account);
        Task DeleteAsync(Guid id);
    }
}