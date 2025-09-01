using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalFinanceManager.Application.Interfaces.Services;
using PersonalFinanceManager.Web.ViewModels;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace PersonalFinanceManager.Web.Controllers
{
    [Authorize]
    public class ReportingController : Controller
    {
        private readonly ITransactionService _transactionService;
        private readonly ICategoryService _categoryService;

        public ReportingController(ITransactionService transactionService, ICategoryService categoryService)
        {
            _transactionService = transactionService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index()
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var transactions = await _transactionService.GetTransactionsForUserAsync(userId);
            var categories = await _categoryService.GetCategoriesForUserAsync(userId);

            var viewModel = new ReportingViewModel
            {
                TotalIncome = transactions.Where(t => t.Type == "Income").Sum(t => t.Amount),
                TotalExpenses = transactions.Where(t => t.Type == "Expense").Sum(t => t.Amount),
                ExpensesByCategory = categories
                    .Where(c => c.Type == "Expense")
                    .Select(c => new CategoryExpenseViewModel
                    {
                        CategoryName = c.Name,
                        TotalExpense = transactions
                            .Where(t => t.CategoryId == c.Id && t.Type == "Expense")
                            .Sum(t => t.Amount)
                    })
                    .OrderByDescending(c => c.TotalExpense)
                    .ToList()
            };

            return View(viewModel);
        }
    }
}