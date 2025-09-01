// PersonalFinanceManager.Web/Controllers/BudgetController.cs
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
    public class BudgetController : Controller
    {
        private readonly IBudgetService _budgetService;
        private readonly ICategoryService _categoryService;

        public BudgetController(IBudgetService budgetService, ICategoryService categoryService)
        {
            _budgetService = budgetService;
            _categoryService = categoryService;
        }
        private async Task PopulateCategories()
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var categories = await _categoryService.GetCategoriesForUserAsync(userId);
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
        }
        public async Task<IActionResult> Index()
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var budgets = await _budgetService.GetBudgetsForUserAsync(userId);
            return View(budgets);
        }

        /* public async Task<IActionResult> Create()
         {
             var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
             var categories = await _categoryService.GetCategoriesForUserAsync(userId);
             if (categories == null || !categories.Any())
             {
                 // Handle the case when there are no categories
                 return RedirectToAction("Index", "Category", new { message = "Please create at least one category before creating a budget." });
             }
             ViewBag.Categories = new SelectList(categories, "Id", "Name");
             return View(new BudgetViewModel());
         }*/

        public async Task<IActionResult> Create()
        {
            await PopulateCategories();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BudgetViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {

                
                    var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                    var budgetDto = new BudgetDto
                    {
                        CategoryId = model.CategoryId,
                        Amount = model.Amount,
                        StartDate = model.StartDate,
                        EndDate = model.EndDate,
                        UserId = userId
                    };
                    // Ensure CategoryId is not empty
                    if (budgetDto.CategoryId == Guid.Empty)
                    {
                        ModelState.AddModelError("CategoryId", "Please select a category.");
                        await PopulateCategories();
                        return View(model);
                    }


                    await _budgetService.CreateBudgetAsync(budgetDto);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "An error occurred while creating the budget: " + ex.Message);
                }
            }

            await PopulateCategories();
            return View(model);
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var budget = await _budgetService.GetBudgetByIdAsync(id);
            if (budget == null)
            {
                return NotFound();
            }

            var viewModel = new BudgetViewModel
            {
                Id = budget.Id,
                CategoryId = budget.CategoryId,
                Amount = budget.Amount,
                StartDate = budget.StartDate,
                EndDate = budget.EndDate
            };

            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            ViewBag.Categories = await _categoryService.GetCategoriesForUserAsync(userId);

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, BudgetViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var budgetDto = new BudgetDto
                {
                    Id = model.Id,
                    CategoryId = model.CategoryId,
                    Amount = model.Amount,
                    StartDate = model.StartDate,
                    EndDate = model.EndDate,
                    UserId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier))
                };

                await _budgetService.UpdateBudgetAsync(budgetDto);
                return RedirectToAction(nameof(Index));
            }

            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            ViewBag.Categories = await _categoryService.GetCategoriesForUserAsync(userId);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _budgetService.DeleteBudgetAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}