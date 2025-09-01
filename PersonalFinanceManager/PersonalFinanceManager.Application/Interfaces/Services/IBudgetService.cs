// PersonalFinanceManager.Application/Interfaces/Services/IBudgetService.cs
using PersonalFinanceManager.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PersonalFinanceManager.Application.Interfaces.Services
{
    public interface IBudgetService
    {
        Task<BudgetDto> GetBudgetByIdAsync(Guid id);
        Task<IEnumerable<BudgetDto>> GetBudgetsForUserAsync(Guid userId);
        Task<IEnumerable<BudgetDto>> GetActiveBudgetsForUserAsync(Guid userId, DateTime date);
        Task<BudgetDto> CreateBudgetAsync(BudgetDto budgetDto);
        Task UpdateBudgetAsync(BudgetDto budgetDto);
        Task DeleteBudgetAsync(Guid id);
    }
}