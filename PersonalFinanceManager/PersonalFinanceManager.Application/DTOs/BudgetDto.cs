// PersonalFinanceManager.Application/DTOs/BudgetDto.cs
using System;

namespace PersonalFinanceManager.Application.DTOs
{
    public class BudgetDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid CategoryId { get; set; }
        public string CategoryName { get; set; }
        public decimal Amount { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}