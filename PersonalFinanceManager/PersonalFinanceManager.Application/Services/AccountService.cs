using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using PersonalFinanceManager.Application.DTOs;
using PersonalFinanceManager.Application.Interfaces;
using PersonalFinanceManager.Application.Interfaces.Services;
using PersonalFinanceManager.Domain.Entities;

namespace PersonalFinanceManager.Application.Services
{
    public class AccountService : IAccountService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public AccountService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<AccountDto> GetAccountByIdAsync(Guid id)
        {
            var account = await _unitOfWork.AccountRepository.GetByIdAsync(id);
            return _mapper.Map<AccountDto>(account);
        }

        public async Task<IEnumerable<AccountDto>> GetAccountsForUserAsync(Guid userId)
        {
            var accounts = await _unitOfWork.AccountRepository.GetAllForUserAsync(userId);
            return _mapper.Map<IEnumerable<AccountDto>>(accounts);
        }

        public async Task<AccountDto> CreateAccountAsync(AccountDto accountDto)
        {
            var account = _mapper.Map<Account>(accountDto);
            await _unitOfWork.AccountRepository.AddAsync(account);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<AccountDto>(account);
        }

        public async Task UpdateAccountAsync(AccountDto accountDto)
        {
            var account = await _unitOfWork.AccountRepository.GetByIdAsync(accountDto.Id);
            if (account == null)
            {
                throw new ApplicationException($"Account with id {accountDto.Id} not found.");
            }

            _mapper.Map(accountDto, account);
            await _unitOfWork.AccountRepository.UpdateAsync(account);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAccountAsync(Guid id)
        {
            await _unitOfWork.AccountRepository.DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}