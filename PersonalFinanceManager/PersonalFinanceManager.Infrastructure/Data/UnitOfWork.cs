using System.Threading.Tasks;
using PersonalFinanceManager.Application.Interfaces;
using PersonalFinanceManager.Domain.Interfaces.Repositories;
using PersonalFinanceManager.Infrastructure.Repositories;

namespace PersonalFinanceManager.Infrastructure.Data
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly FinanceDbContext _context;

        public IUserRepository UserRepository { get; }
        public IAccountRepository AccountRepository { get; }
        public ICategoryRepository CategoryRepository { get; }
        public ITransactionRepository TransactionRepository { get; }

        public IBudgetRepository BudgetRepository { get; }

        public UnitOfWork(FinanceDbContext context)
        {
            _context = context;
            UserRepository = new UserRepository(_context);
            AccountRepository = new AccountRepository(_context);
            CategoryRepository = new CategoryRepository(_context);
            TransactionRepository = new TransactionRepository(_context);
            BudgetRepository = new BudgetRepository(_context);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}