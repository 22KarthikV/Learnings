using System;
using System.Collections.Generic;
using System.Transactions;

namespace PersonalFinanceManager.Domain.Entities
{
    public class Account
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public decimal Balance { get; set; }
        public string Type { get; set; }  // e.g., "Bank", "Cash", "Credit Card"
        public Guid UserId { get; set; }
        public User User { get; set; }
        public List<Transaction> Transactions { get; set; }
    }
}