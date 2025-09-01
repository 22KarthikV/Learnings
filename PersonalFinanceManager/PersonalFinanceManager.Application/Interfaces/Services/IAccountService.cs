using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PersonalFinanceManager.Application.DTOs;

namespace PersonalFinanceManager.Application.Interfaces.Services
{
    public interface IAccountService
    {
        Task<AccountDto> GetAccountByIdAsync(Guid id);
        Task<IEnumerable<AccountDto>> GetAccountsForUserAsync(Guid userId);
        Task<AccountDto> CreateAccountAsync(AccountDto accountDto);
        Task UpdateAccountAsync(AccountDto accountDto);
        Task DeleteAccountAsync(Guid id);
    }
}