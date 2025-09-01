using eCommerce.Products.Core.DTOs.RequestDTOs;
using eCommerce.Products.Core.DTOs.ResponseDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Products.Core.Contracts.Services
{
    public interface IProductService
    {
        Task<ProductCreateResponseDTO> CreateProductAsync(ProductCreateRequestDTO productCreate);
        Task<ProductUpdateResponseDTO> UpdateProductByIdAsync(string productId, ProductUpdateRequestDTO productUpdate);

        Task<ProductUpdateResponseDTO> UpdateProductInStockAsync(string productId, bool inStock);
        Task<IEnumerable<ProductGetResponseDTO>> GetAllProductsAsync();
        Task<ProductGetResponseDTO> GetProductByIdAsync(string productId);

        Task<IEnumerable<ProductGetResponseDTO>> GetProductsByNameAsync(string searchName);
        Task<ProductDeleteResponseDTO> DeleteProduct(string productId);




    }
}
