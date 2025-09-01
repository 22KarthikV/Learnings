using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Threading.Tasks;
using AutoMapper;
using PersonalFinanceManager.Application.DTOs;
using PersonalFinanceManager.Application.Interfaces;
using PersonalFinanceManager.Application.Interfaces.Services;
using PersonalFinanceManager.Domain.Entities;

namespace PersonalFinanceManager.Application.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public TransactionService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<TransactionDto> GetTransactionByIdAsync(Guid id)
        {
            var transaction = await _unitOfWork.TransactionRepository.GetByIdAsync(id);
            return _mapper.Map<TransactionDto>(transaction);
        }


        public async Task<IEnumerable<TransactionDto>> GetTransactionsForUserAsync(Guid userId)
        {
            var transactions = await _unitOfWork.TransactionRepository.GetAllForUserAsync(userId);
            
            return _mapper.Map<IEnumerable<TransactionDto>>(transactions);
        }
        public async Task<IEnumerable<TransactionDto>> GetTransactionsForUserByDateRangeAsync(Guid userId, DateTime startDate, DateTime endDate)
        {
            var transactions = await _unitOfWork.TransactionRepository.GetForUserByDateRangeAsync(userId, startDate, endDate);
            return _mapper.Map<IEnumerable<TransactionDto>>(transactions);
        }

        public async Task<TransactionDto> CreateTransactionAsync(TransactionDto transactionDto)
        {
            var transaction = _mapper.Map<Transaction>(transactionDto);

            // Ensure these exist
            transaction.Category = await _unitOfWork.CategoryRepository.GetByIdAsync(transactionDto.CategoryId);
            transaction.Account = await _unitOfWork.AccountRepository.GetByIdAsync(transactionDto.AccountId);
            var account = await _unitOfWork.AccountRepository.GetByIdAsync(transactionDto.AccountId);
            if (account == null)
            {
                throw new InvalidOperationException("Invalid Account");
            }

            if (transaction.Category == null || transaction.Account == null)
            {
                throw new InvalidOperationException("Invalid Category or Account");
            }
            // Update account balance
            if (transaction.Type == "Income")
            {
                account.Balance += transaction.Amount;
            }
            else if (transaction.Type == "Expense")
            {
                account.Balance -= transaction.Amount;
            }
            await _unitOfWork.TransactionRepository.AddAsync(transaction);
            await _unitOfWork.AccountRepository.UpdateAsync(account);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<TransactionDto>(transaction);
        }

        public async Task UpdateTransactionAsync(TransactionDto transactionDto)
        {
            var transaction = await _unitOfWork.TransactionRepository.GetByIdAsync(transactionDto.Id);
            if (transaction == null)
            {
                throw new ApplicationException($"Transaction with id {transactionDto.Id} not found.");
            }

            _mapper.Map(transactionDto, transaction);
            await _unitOfWork.TransactionRepository.UpdateAsync(transaction);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteTransactionAsync(Guid id)
        {
            await _unitOfWork.TransactionRepository.DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
        }
        public async Task<bool> HasTransactionsForAccountAsync(Guid accountId)
        {
            return await _unitOfWork.TransactionRepository.HasTransactionsForAccountAsync(accountId);
        }
    }
}