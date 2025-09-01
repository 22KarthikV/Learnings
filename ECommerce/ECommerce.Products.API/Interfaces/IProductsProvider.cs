using ECommerce.Products.API.Models;
using ECommerce.Products.API.Models.DTO_s;

namespace ECommerce.Products.API.Interfaces
{
    public interface IProductsProvider
    {
        Task<(bool IsSuccess, IEnumerable<ProductsDTO> products, string ErrorMessage)> GetProductsAsync();

        Task<(bool IsSuccess, ProductsDTO product, string ErrorMessage)> GetProductByIdAsync(int id);

        Task<(bool IsSuccess, ProductsDTO productDto, string ErrorMessage)> AddProductAsync(Product product);

        Task<(bool IsSuccess, ProductsDTO productsDto, string ErrorMessage)> UpdateProductAsync(Product product, int id);
    }
}
