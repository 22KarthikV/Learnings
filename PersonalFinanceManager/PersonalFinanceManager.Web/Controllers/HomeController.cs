/*using Microsoft.AspNetCore.Mvc;
using PersonalFinanceManager.Application.Interfaces.Services;
using PersonalFinanceManager.Web.Models;
using PersonalFinanceManager.Web.ViewModels;
using System.Diagnostics;
using System.Security.Claims;

namespace PersonalFinanceManager.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ITransactionService _transactionService;

        public HomeController(ILogger<HomeController> logger, ITransactionService transactionService)
        {
            _logger = logger;
            _transactionService = transactionService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        *//*public async Task<IActionResult> Index()
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var transactions = await _transactionService.GetTransactionsForUserAsync(userId);

            var viewModel = new DashboardViewModel
            {
                TotalIncome = transactions.Where(t => t.Type == "Income").Sum(t => t.Amount),
                TotalExpenses = transactions.Where(t => t.Type == "Expense").Sum(t => t.Amount),
                Balance = transactions.Where(t => t.Type == "Income").Sum(t => t.Amount) - transactions.Where(t => t.Type == "Expense").Sum(t => t.Amount),
                RecentTransactions = transactions.OrderByDescending(t => t.Date).Take(5).ToList()
            };

            return View(viewModel);
        }*//*
    }
}
*/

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
    public class HomeController : Controller
    {
        private readonly ITransactionService _transactionService;

        public HomeController(ITransactionService transactionService)
        {
            _transactionService = transactionService;
        }

        public async Task<IActionResult> Index()
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var transactions = await _transactionService.GetTransactionsForUserAsync(userId);

            var viewModel = new DashboardViewModel
            {
                TotalIncome = transactions.Where(t => t.Type == "Income").Sum(t => t.Amount),
                TotalExpenses = transactions.Where(t => t.Type == "Expense").Sum(t => t.Amount),
                Balance = transactions.Where(t => t.Type == "Income").Sum(t => t.Amount) - transactions.Where(t => t.Type == "Expense").Sum(t => t.Amount),
                RecentTransactions = transactions.OrderByDescending(t => t.Date).Take(5).ToList()
            };

            return View(viewModel);
        }
    }
}