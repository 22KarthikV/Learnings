using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PersonalFinanceManager.Domain.Entities;

namespace PersonalFinanceManager.Domain.Interfaces.Repositories
{
    public interface ICategoryRepository
    {
        Task<Category> GetByIdAsync(Guid id);
        Task<IEnumerable<Category>> GetAllAsync();
        Task<IEnumerable<Category>> GetAllForUserAsync(Guid userId);
        Task AddAsync(Category category);
        Task UpdateAsync(Category category);
        Task DeleteAsync(Guid id);
    }
}