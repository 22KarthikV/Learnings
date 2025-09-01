using System;
using System.ComponentModel.DataAnnotations;

namespace PersonalFinanceManager.Web.ViewModels
{
    public class TransactionViewModel
    {
        public Guid Id { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        public decimal Amount { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Required]
        
        public string Description { get; set; }

        [Required]
        public string Type { get; set; }

        [Required]
        public Guid CategoryId { get; set; }

        [Required]
        public Guid AccountId { get; set; }
    }
}