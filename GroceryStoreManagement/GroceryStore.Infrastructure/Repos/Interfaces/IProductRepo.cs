using GroceryStore.Domain.Models.DTOs;
using GroceryStore.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GroceryStore.Infrastructure.Repos.Interfaces
{
    public interface IProductRepo
    {
        Task<IEnumerable<Product>> GetAllProductAsync();

        Task<Product> GetProductByIdAsync(int id);

        Task<Product> AddProductAsync(ProductDTO product);

        Task UpdateProductAsync(ProductDTO product);
        Task DeleteProductAsync(int id);

    }
}
