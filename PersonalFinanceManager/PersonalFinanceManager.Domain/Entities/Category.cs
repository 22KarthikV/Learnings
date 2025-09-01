using System;
using System.Collections.Generic;
using System.Transactions;

namespace PersonalFinanceManager.Domain.Entities
{
    public class Category
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string Type { get; set; }  // "Income" or "Expense"
        public string? IconName{ get; set; }
        public Guid? UserId { get; set; }  // Null for predefined categories
        public User User { get; set; }
        public List<Transaction> Transactions { get; set; }
        public List<Budget> Budgets { get; set; }
    }
}