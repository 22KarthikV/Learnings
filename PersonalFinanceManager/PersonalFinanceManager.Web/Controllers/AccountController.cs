using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalFinanceManager.Application.DTOs;
using PersonalFinanceManager.Application.Interfaces.Services;
using PersonalFinanceManager.Web.ViewModels;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace PersonalFinanceManager.Web.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private readonly IAccountService _accountService;
        private readonly ITransactionService _transactionService;

        public AccountController(IAccountService accountService, ITransactionService transactionService)
        {
            _accountService = accountService;
            _transactionService = transactionService;
        }

        public async Task<IActionResult> Index()
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var accounts = await _accountService.GetAccountsForUserAsync(userId);
            return View(accounts);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AccountDto model)
        {
            if (ModelState.IsValid)
            {
                var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                model.UserId = userId;
                await _accountService.CreateAccountAsync(model);
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var account = await _accountService.GetAccountByIdAsync(id);
            if (account == null)
            {
                return NotFound();
            }
            var viewModel = new AccountViewModel
            {
                Id = account.Id,
                Name = account.Name,
                Balance = account.Balance,
                Type = account.Type
            };
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, AccountViewModel viewModel)
        {
            if (id != viewModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var accountDto = new AccountDto
                {
                    Id = viewModel.Id,
                    Name = viewModel.Name,
                    Balance = viewModel.Balance,
                    Type = viewModel.Type,
                    UserId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier))
                };

                await _accountService.UpdateAccountAsync(accountDto);
                return RedirectToAction(nameof(Index));
            }
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var hasTransactions = await _transactionService.HasTransactionsForAccountAsync(id);
                if (hasTransactions)
                {
                    TempData["ErrorMessage"] = "Cannot delete account with associated transactions. Please delete or move the transactions first.";
                    return RedirectToAction(nameof(Index));
                }

                await _accountService.DeleteAccountAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                // Log the error
                TempData["ErrorMessage"] = "An error occurred while deleting the account: " + ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }


    }
}