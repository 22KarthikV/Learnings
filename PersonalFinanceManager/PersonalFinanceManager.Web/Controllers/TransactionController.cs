using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PersonalFinanceManager.Application.DTOs;
using PersonalFinanceManager.Application.Interfaces.Services;
using PersonalFinanceManager.Web.ViewModels;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace PersonalFinanceManager.Web.Controllers
{
    [Authorize]
    public class TransactionController : Controller
    {
        private readonly ITransactionService _transactionService;
        private readonly ICategoryService _categoryService;
        private readonly IAccountService _accountService;

        public TransactionController(ITransactionService transactionService, ICategoryService categoryService, IAccountService accountService)
        {
            _transactionService = transactionService;
            _categoryService = categoryService;
            _accountService = accountService;
        }
        private async Task PopulateDropdowns()
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var categories = await _categoryService.GetCategoriesForUserAsync(userId);
            var accounts = await _accountService.GetAccountsForUserAsync(userId);

            ViewBag.Categories = new SelectList(categories, "Id", "Name");
            ViewBag.Accounts = new SelectList(accounts, "Id", "Name");
        }

        public async Task<IActionResult> Index()
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var transactions = await _transactionService.GetTransactionsForUserAsync(userId);
            return View(transactions);
        }
        public async Task<IActionResult> Details(Guid id)
        {
            var transaction = await _transactionService.GetTransactionByIdAsync(id);
            if (transaction == null)
            {
                return NotFound();
            }
            return View(transaction);
        }
        private async Task PopulateDropDowns(Guid userId)
        {
            ViewBag.Categories = new SelectList(await _categoryService.GetCategoriesForUserAsync(userId), "Id", "Name");
            ViewBag.Accounts = new SelectList(await _accountService.GetAccountsForUserAsync(userId), "Id", "Name");
        }

        /* public async Task<IActionResult> Create()
         {
             var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
             ViewBag.Categories = await _categoryService.GetCategoriesForUserAsync(userId);
             ViewBag.Accounts = await _accountService.GetAccountsForUserAsync(userId);
             return View();
         }*/
        public async Task<IActionResult> Create()
        {
            await PopulateDropdowns();
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TransactionViewModel model)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            if (ModelState.IsValid)
            {
                

                // Verify that the Category and Account exist
                var category = await _categoryService.GetCategoryByIdAsync(model.CategoryId);
                var account = await _accountService.GetAccountByIdAsync(model.AccountId);

                if (category == null || account == null)
                {
                    if (category == null)
                        ModelState.AddModelError("CategoryId", "Invalid Category selected");
                    if (account == null)
                        ModelState.AddModelError("AccountId", "Invalid Account selected");
                    return View(model);
                }

                var transactionDto = new TransactionDto
                {
                    Date = model.Date,
                    Description = model.Description,
                    Amount = model.Amount,
                    Type = model.Type,
                    CategoryId = model.CategoryId,
                    AccountId = model.AccountId,
                    UserId = userId
                };

                await _transactionService.CreateTransactionAsync(transactionDto);
                return RedirectToAction(nameof(Index));
            }

            // If we got this far, something failed, redisplay form
            /*var categories = await _categoryService.GetCategoriesForUserAsync(Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)));
            var accounts = await _accountService.GetAccountsForUserAsync(Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)));
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
            ViewBag.Accounts = new SelectList(accounts, "Id", "Name");*/
            await PopulateDropdowns();
            return View(model);
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var transaction = await _transactionService.GetTransactionByIdAsync(id);
            if (transaction == null)
            {
                return NotFound();
            }

            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            ViewBag.Categories = new SelectList(await _categoryService.GetCategoriesForUserAsync(userId), "Id", "Name", transaction.CategoryId);
            ViewBag.Accounts = new SelectList(await _accountService.GetAccountsForUserAsync(userId), "Id", "Name", transaction.AccountId);

            var viewModel = new TransactionViewModel
            {
                Id = transaction.Id,
                Date = transaction.Date,
                Description = transaction.Description,
                Amount = transaction.Amount,
                Type = transaction.Type,
                CategoryId = transaction.CategoryId,
                AccountId = transaction.AccountId
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, TransactionViewModel viewModel)
        {
            if (id != viewModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var UserId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                    var transactionDto = new TransactionDto
                    {
                        Id = viewModel.Id,
                        Date = viewModel.Date,
                        Description = viewModel.Description,
                        Amount = viewModel.Amount,
                        Type = viewModel.Type,
                        CategoryId = viewModel.CategoryId,
                        AccountId = viewModel.AccountId,
                        UserId = UserId
                    };

                    // Fetch existing transaction to ensure we're not overwriting with null values
                    var existingTransaction = await _transactionService.GetTransactionByIdAsync(id);
                    if (existingTransaction != null)
                    {
                        // Only update fields that are not null or default
                        if (transactionDto.CategoryId == Guid.Empty)
                            transactionDto.CategoryId = existingTransaction.CategoryId;
                        if (transactionDto.AccountId == Guid.Empty)
                            transactionDto.AccountId = existingTransaction.AccountId;
                    }

                    await _transactionService.UpdateTransactionAsync(transactionDto);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception)
                {
                    ModelState.AddModelError("", "Unable to save changes. Try again, and if the problem persists, see your system administrator.");
                }
            }

            await PopulateDropdowns();
            return View(viewModel);
        }

        public async Task<IActionResult> Delete(Guid id)
        {
            var transaction = await _transactionService.GetTransactionByIdAsync(id);
            if (transaction == null)
            {
                return NotFound();
            }

            return View(transaction);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            await _transactionService.DeleteTransactionAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}