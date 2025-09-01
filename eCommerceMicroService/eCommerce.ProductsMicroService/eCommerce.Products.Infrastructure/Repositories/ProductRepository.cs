using AutoMapper;
using eCommerce.Products.Core.Contracts.Repositories;
using eCommerce.Products.Core.Entities;
using eCommerce.Products.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.Products.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _dbContext;
        private readonly ILogger<ProductRepository> _logger;
        private readonly IMapper _mapper;

        public ProductRepository(AppDbContext dbContext, ILogger<ProductRepository> logger, IMapper mapper)
        {
            _dbContext = dbContext;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task<Product> AddProductAsync(Product product)
        {
            if(product == null)
            {
                throw new ArgumentNullException(nameof(product));
            }


            try
            {
                
                await _dbContext.Products.AddAsync(product);
                await _dbContext.SaveChangesAsync();
                return product;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding product.");
                throw;
            }

        }

        public async Task<Boolean> DeleteProductByIdAsync(string productId)
        {
            var product = await _dbContext.Products.FirstOrDefaultAsync(p => p.ProductId == productId);
            if (product == null)
            {
                return false;
            }


            try
            {
                _dbContext.Products.Remove(product);
                await _dbContext.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting product with ID {productId}.");
                throw;
            }


        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {

            try
            {
                return await _dbContext.Products.ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all products.");
                throw;
            }

        }

        public async Task<Product> GetProductByIdAsync(string productId)
        {
            try
            {
                var product = await _dbContext.Products.FirstOrDefaultAsync(id => id.ProductId == productId);
                if (product == null)
                {
                    return null;
                }
                return product;
            }
            
            catch(Exception ex)
            {

                _logger.LogError(ex, $"Error retrieving product with ID {productId}.");
                throw;

            }

        }

        public async Task<IEnumerable<Product>> GetProductByName(string searchName)
        {
            try
            {
                var products =  await _dbContext.Products.Where(p => EF.Functions.Like(p.ProductName, $"%{searchName}%")).ToListAsync();
                if(products == null)
                {
                    return null;
                }
                return products.ToList();
            }
            catch(Exception ex)
            {

                _logger.LogError(ex, $"Error retrieving products with name like '{searchName}'.");
                throw;

            }
        }

        public async Task<Product> UpdateProductByIdAsync(string productId, Product updatedProduct)
        {
            try
            {
                var existingProduct = await _dbContext.Products.FirstOrDefaultAsync(p => p.ProductId == productId);
                if (existingProduct == null)
                {
                    return null;
                }

                _mapper.Map(updatedProduct, existingProduct);

                _dbContext.Products.Update(existingProduct);
                await _dbContext.SaveChangesAsync();

                return existingProduct;
            }
            catch(Exception ex)
            {

                _logger.LogError(ex, $"Error updating product with ID {productId}.");
                throw;

            }


        }

        public async Task<Product> UpdateProductInStockAsync(string productId, bool inStock)
        {
            try
            {

                if (string.IsNullOrWhiteSpace(productId))
                {
                    throw new ArgumentException("Product ID cannot be null or empty.", nameof(productId));
                }

                var existingProduct = await _dbContext.Products.FirstOrDefaultAsync(p => p.ProductId == productId);
                if (existingProduct == null) 
                {
                     _logger.LogWarning("Product with ID '{ProductId}' not found.", productId);
                    return null;
                }

                existingProduct.InStock = inStock;
            
                await _dbContext.SaveChangesAsync();
                _logger.LogInformation("Product with ID '{ProductId}' stock status updated to {InStock}.", productId, inStock);
                return existingProduct;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while updating stock status for product with ID '{ProductId}'.", productId);
                throw; // Re-throw or handle as needed
            }

            
        }
    }
}
