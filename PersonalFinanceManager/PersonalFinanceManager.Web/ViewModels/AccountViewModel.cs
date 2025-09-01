using System;
using System.ComponentModel.DataAnnotations;

namespace PersonalFinanceManager.Web.ViewModels
{
    public class AccountViewModel
    {
        public Guid Id { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 2)]
        public string Name { get; set; }

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Balance must be a positive number.")]
        public decimal Balance { get; set; }

        [Required]
        public string Type { get; set; }
    }
}