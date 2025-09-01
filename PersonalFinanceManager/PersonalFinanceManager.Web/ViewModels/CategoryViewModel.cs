using System;
using System.ComponentModel.DataAnnotations;

namespace PersonalFinanceManager.Web.ViewModels
{
    public class CategoryViewModel
    {
        public Guid Id { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 2)]
        public string Name { get; set; }

        [Required]
        public string Type { get; set; }

        [Required]
        public string IconName { get; set; }
    }
}