// PersonalFinanceManager.Web/ViewModels/ReportingViewModel.cs
using System.Collections.Generic;

namespace PersonalFinanceManager.Web.ViewModels
{
    public class ReportingViewModel
    {
        public decimal TotalIncome { get; set; }
        public decimal TotalExpenses { get; set; }
        public List<CategoryExpenseViewModel> ExpensesByCategory { get; set; }
    }

    public class CategoryExpenseViewModel
    {
        public string CategoryName { get; set; }
        public decimal TotalExpense { get; set; }
    }
}