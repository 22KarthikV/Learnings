using System;

namespace PersonalFinanceManager.Domain.Entities
{
    public class Transaction
    {
        public Guid Id { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }
        public string Type { get; set; }  // "Income", "Expense", or "Transfer"
        public Guid UserId { get; set; }
        public User User { get; set; }
        public Guid CategoryId { get; set; }
        public Category Category { get; set; }
        public Guid AccountId { get; set; }
        public Account Account { get; set; }
        public Guid? ToAccountId { get; set; }  // For transfers
        public Account ToAccount { get; set; }
    }
}