using AutoMapper;
using ECommerce.Products.API.Data;
using ECommerce.Products.API.Interfaces;
using ECommerce.Products.API.Models;
using ECommerce.Products.API.Models.DTO_s;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace ECommerce.Products.API.Providers
{
    public class ProductsProvider : IProductsProvider
    {
        private readonly ProductsDbContext dbContext;
        private readonly ILogger<ProductsProvider> logger;
        private readonly IMapper mapper;

        public ProductsProvider(ProductsDbContext dbContext, ILogger<ProductsProvider> logger, IMapper mapper)
        {
            this.dbContext = dbContext;
            this.logger = logger;
            this.mapper = mapper;

        }

        public async Task<(bool IsSuccess, IEnumerable<ProductsDTO> products, string ErrorMessage)> GetProductsAsync()
        {
            try
            {
                var products = await dbContext.Products.ToListAsync();
                if(products!= null  && products.Any() )
                {
                    var result = mapper.Map<IEnumerable<ProductsDTO>>( products );
                    return (true, result, null);
                }
                return (false, null, "Products Not Found");
            }
            catch (Exception ex)
            {
                logger?.LogError(ex.ToString());
                return (false, null, ex.Message);
            }
        }

        public async Task<(bool IsSuccess, ProductsDTO product, string ErrorMessage)> GetProductByIdAsync(int id)
        {
            try
            {
                var product = await dbContext.Products.FindAsync(id);
                if (product != null)
                {
                    var result = mapper.Map<ProductsDTO>(product);
                    return (true, result, null);
                }
                return (false, null, "Product Not Found");
            }
            catch (Exception ex)
            {
                logger?.LogError(ex.ToString());
                return (false, null, ex.Message);
            }

        }


        public async Task<(bool IsSuccess, ProductsDTO productDto, string ErrorMessage)> AddProductAsync(Product product)
        {
            try
            { 
               if (product == null) // check if product is empty
               {
                    return (false, null, "Product cannot be null");
               }
               
                await dbContext.Products.AddAsync(product);//add the product    
                await dbContext.SaveChangesAsync();//save product to DB
                var productDto = mapper.Map<ProductsDTO>(product); // map the product to dto


                return (true, productDto, "Product Added Successfully");

            }
            catch (Exception ex)
            {
                logger?.LogError(ex.ToString());
                return (false, null, ex.Message);
            }



        }

        public async Task<(bool IsSuccess, ProductsDTO productsDto, string ErrorMessage)> UpdateProductAsync(Product product, int id)
        {
            try
            {
                

                var prod = dbContext.Products.FindAsync(id);
                if (prod == null)
                {
                    return (false, null, "Product cannot be null");

                }

                var prodDto = mapper.Map<ProductsDTO>(product);
                await dbContext.SaveChangesAsync();
                


                return (true, prodDto, "Product Updated Successfully");
            }
            catch (Exception ex)
            {
                logger?.LogError(ex.ToString());
                return (false, null, ex.Message);
            }
        }
    }
}
