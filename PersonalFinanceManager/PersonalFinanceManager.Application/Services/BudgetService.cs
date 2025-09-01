// PersonalFinanceManager.Application/Services/BudgetService.cs
using AutoMapper;
using PersonalFinanceManager.Application.DTOs;
using PersonalFinanceManager.Application.Interfaces;
using PersonalFinanceManager.Application.Interfaces.Services;
using PersonalFinanceManager.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PersonalFinanceManager.Application.Services
{
    public class BudgetService : IBudgetService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public BudgetService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<BudgetDto> GetBudgetByIdAsync(Guid id)
        {
            var budget = await _unitOfWork.BudgetRepository.GetByIdAsync(id);
            return _mapper.Map<BudgetDto>(budget);
        }

        public async Task<IEnumerable<BudgetDto>> GetBudgetsForUserAsync(Guid userId)
        {
            var budgets = await _unitOfWork.BudgetRepository.GetAllForUserAsync(userId);
            return _mapper.Map<IEnumerable<BudgetDto>>(budgets);
        }

        public async Task<IEnumerable<BudgetDto>> GetActiveBudgetsForUserAsync(Guid userId, DateTime date)
        {
            var budgets = await _unitOfWork.BudgetRepository.GetActiveBudgetsForUserAsync(userId, date);
            return _mapper.Map<IEnumerable<BudgetDto>>(budgets);
        }

        public async Task<BudgetDto> CreateBudgetAsync(BudgetDto budgetDto)
        {
            var budget = _mapper.Map<Budget>(budgetDto);
            await _unitOfWork.BudgetRepository.AddAsync(budget);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<BudgetDto>(budget);
        }

        public async Task UpdateBudgetAsync(BudgetDto budgetDto)
        {
            var budget = await _unitOfWork.BudgetRepository.GetByIdAsync(budgetDto.Id);
            if (budget == null)
            {
                throw new ApplicationException($"Budget with id {budgetDto.Id} not found.");
            }

            _mapper.Map(budgetDto, budget);
            await _unitOfWork.BudgetRepository.UpdateAsync(budget);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteBudgetAsync(Guid id)
        {
            await _unitOfWork.BudgetRepository.DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}