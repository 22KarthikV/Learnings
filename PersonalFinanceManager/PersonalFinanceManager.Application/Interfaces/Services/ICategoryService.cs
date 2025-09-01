using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PersonalFinanceManager.Application.DTOs;

namespace PersonalFinanceManager.Application.Interfaces.Services
{
    public interface ICategoryService
    {
        Task<CategoryDto> GetCategoryByIdAsync(Guid id);
        Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync();
        Task<IEnumerable<CategoryDto>> GetCategoriesForUserAsync(Guid userId);
        Task<CategoryDto> CreateCategoryAsync(CategoryDto categoryDto);
        Task UpdateCategoryAsync(CategoryDto categoryDto);
        Task DeleteCategoryAsync(Guid id);
    }
}