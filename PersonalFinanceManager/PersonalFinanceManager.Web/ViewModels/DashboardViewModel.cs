using PersonalFinanceManager.Application.DTOs;
using System.Collections.Generic;

namespace PersonalFinanceManager.Web.ViewModels
{
    public class DashboardViewModel
    {
        public decimal TotalIncome { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal Balance { get; set; }
        public List<TransactionDto> RecentTransactions { get; set; }
    }
}