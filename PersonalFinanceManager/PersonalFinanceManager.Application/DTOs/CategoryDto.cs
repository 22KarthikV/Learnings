using System;

namespace PersonalFinanceManager.Application.DTOs
{
    public class CategoryDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string IconName { get; set; }
        public Guid? UserId { get; set; }
    }
}