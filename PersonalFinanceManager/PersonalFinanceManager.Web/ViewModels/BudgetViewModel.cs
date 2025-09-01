// PersonalFinanceManager.Web/ViewModels/BudgetViewModel.cs
using System;
using System.ComponentModel.DataAnnotations;

namespace PersonalFinanceManager.Web.ViewModels
{
    public class BudgetViewModel
    {
        public Guid Id { get; set; }

        [Required]
        public Guid CategoryId { get; set; }

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Amount must be a positive number.")]
        public decimal Amount { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }
    }
}