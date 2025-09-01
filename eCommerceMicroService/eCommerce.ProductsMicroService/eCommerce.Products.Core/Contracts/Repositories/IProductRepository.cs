using eCommerce.Products.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Products.Core.Contracts.Repositories
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllProductsAsync();

        Task<Product> GetProductByIdAsync(string productId);

        Task<IEnumerable<Product>> GetProductByName(string searchName);

        Task<Product> AddProductAsync(Product product);

        Task<Product> UpdateProductByIdAsync(string productId, Product updatedProduct);

        Task<Product> UpdateProductInStockAsync(string productId, Boolean inStock);

        Task<Boolean> DeleteProductByIdAsync(string productId);
    }
}
