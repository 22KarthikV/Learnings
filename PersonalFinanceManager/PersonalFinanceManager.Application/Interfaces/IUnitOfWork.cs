using PersonalFinanceManager.Domain.Interfaces.Repositories;
using System;
using System.Threading.Tasks;

namespace PersonalFinanceManager.Application.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IUserRepository UserRepository { get; }
        IAccountRepository AccountRepository { get; }
        ICategoryRepository CategoryRepository { get; }
        ITransactionRepository TransactionRepository { get; }
        IBudgetRepository BudgetRepository { get; }

        Task<int> SaveChangesAsync();
    }
}