using GroceryStore.Domain.Models.Entities;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GroceryStore.Infrastructure.Data;

using GroceryStore.Infrastructure.Repos.Interfaces;
using GroceryStore.Domain.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace GroceryStore.Infrastructure.Repos.Repositories
{
    public class ProductRepo : IProductRepo
    {   
        private readonly GroceryStoreDbContext dbContext;
        
        public ProductRepo(GroceryStoreDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<Product> AddProductAsync(ProductDTO addProductDTO)
        {
            var prod = new Product()
            {
                ProductName=addProductDTO.ProductName,
                Price=addProductDTO.Price,
                SupplierId=addProductDTO.SupplierId,
                CategoryId=addProductDTO.CategoryId,
            };

            dbContext.Products.Add(prod);
            await dbContext.SaveChangesAsync();
            return prod;
        }

        public async Task DeleteProductAsync(int id)
        {
            var prod = await dbContext.FindAsync<Product>(id);
            if (prod != null)
            {
                dbContext.Products.Remove(prod);
                await dbContext.SaveChangesAsync();
            }


        }

        public async Task<IEnumerable<Product>> GetAllProductAsync()
        {
            return await dbContext.Products.
                Include(p => p.Category).
                Include(p => p.Supplier).ToListAsync();

        }

        public async Task<Product> GetProductByIdAsync(int id)
        {
            return await dbContext.Products.
                Include(p => p.Category).
                Include(p => p.Supplier).FirstOrDefaultAsync(p => p.ProductId == id);
        }

        public async Task UpdateProductAsync(ProductDTO UpdateProductDTO)
        {
            var prod = new Product()
            {
                ProductName = UpdateProductDTO.ProductName,
                Price = UpdateProductDTO.Price,
                SupplierId = UpdateProductDTO.SupplierId,
                CategoryId = UpdateProductDTO.CategoryId,
            };

            dbContext.Entry(prod).State = EntityState.Modified;
            await dbContext.SaveChangesAsync();
        }
    }
}
