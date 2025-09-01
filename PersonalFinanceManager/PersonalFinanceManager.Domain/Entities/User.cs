using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;

namespace PersonalFinanceManager.Domain.Entities
{
    public class User : IdentityUser<Guid>
    {
        public DateTime CreatedAt { get; set; }
        public DateTime? LastLoginAt { get; set; }
        public List<Account> Accounts { get; set; }
        public List<Transaction> Transactions { get; set; }
        public bool IsAdmin { get; set; }
    }
}