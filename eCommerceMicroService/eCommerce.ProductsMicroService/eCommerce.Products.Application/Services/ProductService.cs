using AutoMapper;
using eCommerce.Products.Core.Contracts.Repositories;
using eCommerce.Products.Core.Contracts.Services;
using eCommerce.Products.Core.DTOs.RequestDTOs;
using eCommerce.Products.Core.DTOs.ResponseDTOs;
using eCommerce.Products.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Products.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;
        private readonly IMapper _mapper;

        public ProductService(IProductRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ProductCreateResponseDTO> CreateProductAsync(ProductCreateRequestDTO productCreate)
        {
            if(productCreate == null)
            {
                throw new ArgumentNullException(nameof(productCreate));
            }

            var productEntity = _mapper.Map<Product>(productCreate);
            var createdProduct = await _repository.AddProductAsync(productEntity);
            var response =  _mapper.Map<ProductCreateResponseDTO>(createdProduct);

            response.ResponseMessage = "Product created successfully.";

            return response;

        }

        public async Task<IEnumerable<ProductGetResponseDTO>> GetAllProductsAsync()
        {
            var products = await _repository.GetAllProductsAsync();
            return _mapper.Map<IEnumerable<ProductGetResponseDTO>>(products);

        }

        public async Task<ProductGetResponseDTO> GetProductByIdAsync(string productId)
        {

            if (string.IsNullOrWhiteSpace(productId))
            {
                throw new ArgumentException("Product ID cannot be null or empty.", nameof(productId));
            }

            var product = await _repository.GetProductByIdAsync(productId);
            if(product == null)
            {
                new KeyNotFoundException($"Product with ID {productId} not found.");
            }

            return _mapper.Map<ProductGetResponseDTO>(product);

        }

        public async Task<IEnumerable<ProductGetResponseDTO>> GetProductsByNameAsync(string searchName)
        {
            var products = await _repository.GetProductByName(searchName);
            if(products == null)
            {
                return null;
            }

            var reponse = _mapper.Map<IEnumerable<ProductGetResponseDTO>>(products);
            return reponse;
        }

        public async Task<ProductUpdateResponseDTO> UpdateProductByIdAsync(string productId, ProductUpdateRequestDTO productUpdate)
        {

            if (string.IsNullOrWhiteSpace(productId))
            {
                throw new ArgumentException("Product ID cannot be null or empty.", nameof(productId));
            }

            var existingProduct = await _repository.GetProductByIdAsync(productId);
            if (existingProduct == null)
            {
                throw new KeyNotFoundException($"Product with ID {productId} not found.");
            }

            // Map updated fields
            _mapper.Map(productUpdate, existingProduct);

            var updatedProduct = await _repository.UpdateProductByIdAsync(productId, existingProduct);
            var response = _mapper.Map<ProductUpdateResponseDTO>(updatedProduct);
            response.ResponseMessage = "Product updated successfully.";

            return response;

        }



        public async Task<ProductDeleteResponseDTO> DeleteProduct(string productId)
        {
            if (string.IsNullOrWhiteSpace(productId))
            {
                throw new ArgumentException("Product ID cannot be null or empty.", nameof(productId));
            }

            var existingProduct = await _repository.GetProductByIdAsync(productId);
            if (existingProduct == null)
            {
                throw new KeyNotFoundException($"Product with ID {productId} not found.");
            }

            var response = _mapper.Map<ProductDeleteResponseDTO>(existingProduct);
            var isDeleted = await _repository.DeleteProductByIdAsync(productId);
            if(isDeleted == false)
            {
                response.ResponseMessage = "Failure deleting the product.";
            }

            response.ResponseMessage = "Product deleted successfully.";
            return response;

        }

        

        public async Task<ProductUpdateResponseDTO> UpdateProductInStockAsync(string productId, bool inStock)
        {
            var productExists = await _repository.GetProductByIdAsync(productId);
            if (productExists == null)
            {
                throw new KeyNotFoundException($"Product with ID {productId} not found.");
            }

            var updatedProduct = await _repository.UpdateProductInStockAsync(productId, inStock);
            if(updatedProduct == null)
            {
                return null;
            }
            var respone = _mapper.Map<ProductUpdateResponseDTO>(updatedProduct);
            respone.ResponseMessage = $"Product stock is updated to {inStock}";
            return respone;
        }
    }
}
