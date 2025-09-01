// PersonalFinanceManager.Infrastructure/Repositories/BudgetRepository.cs
using Microsoft.EntityFrameworkCore;
using PersonalFinanceManager.Domain.Entities;
using PersonalFinanceManager.Domain.Interfaces.Repositories;
using PersonalFinanceManager.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PersonalFinanceManager.Infrastructure.Repositories
{
    public class BudgetRepository : IBudgetRepository
    {
        private readonly FinanceDbContext _context;

        public BudgetRepository(FinanceDbContext context)
        {
            _context = context;
        }

        public async Task<Budget> GetByIdAsync(Guid id)
        {
            return await _context.Budgets
                .Include(b => b.Category)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<IEnumerable<Budget>> GetAllForUserAsync(Guid userId)
        {
            return await _context.Budgets
                .Include(b => b.Category)
                .Where(b => b.UserId == userId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Budget>> GetActiveBudgetsForUserAsync(Guid userId, DateTime date)
        {
            return await _context.Budgets
                .Include(b => b.Category)
                .Where(b => b.UserId == userId && b.StartDate <= date && b.EndDate >= date)
                .ToListAsync();
        }

        public async Task AddAsync(Budget budget)
        {
            await _context.Budgets.AddAsync(budget);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Budget budget)
        {
            _context.Budgets.Update(budget);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var budget = await _context.Budgets.FindAsync(id);
            if (budget != null)
            {
                _context.Budgets.Remove(budget);
                await _context.SaveChangesAsync();
            }
        }
    }
}