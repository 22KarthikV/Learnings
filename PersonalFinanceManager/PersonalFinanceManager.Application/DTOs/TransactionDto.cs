using System;

namespace PersonalFinanceManager.Application.DTOs
{
    public class TransactionDto
    {
        public Guid Id { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }
        public string Type { get; set; }
        public Guid UserId { get; set; }
        public Guid CategoryId { get; set; }
        public string CategoryName { get; set; }
        public Guid AccountId { get; set; }
        public string AccountName { get; set; }
        public Guid? ToAccountId { get; set; }
    }
}