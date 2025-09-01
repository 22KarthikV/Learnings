using GroceryStore.Domain.Models.DTOs;
using GroceryStore.Domain.Models.Entities;
using GroceryStore.Infrastructure.Data;
using GroceryStore.Infrastructure.Repos.Interfaces;
using GroceryStore.Infrastructure.Repos.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GroceryStore.Web.Controllers
{


    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {

        /*private readonly IProductRepo productRepo;

        public ProductController(IProductRepo productRepo)
        {
            this.productRepo = productRepo;

        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            var products = await productRepo.GetAllProductAsync();
            return Ok(products);
        }

        [HttpGet("{id:int}")]
        
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            var product = await productRepo.GetProductByIdAsync(id);
            return Ok(product);
        }

        [HttpPost]
        public async Task<ActionResult<Product>> CreateProduct(ProductDTO productDTO)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
           

            var created = await productRepo.AddProductAsync(productDTO);
            return Ok(created);
        }

        [HttpPost("{id:int}")]
        public async Task<IActionResult> UpdateProduct(int id , ProductDTO productDTO)
        {
            if(id!=productDTO.ProductId)
            {
                return BadRequest();
            }

            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                await productRepo.UpdateProductAsync(productDTO);
            }
            catch(DbUpdateConcurrencyException)
            {
                if(!await ProductExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return NoContent();


        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var prod = await productRepo.GetProductByIdAsync(id);
            if(prod == null)
            {
                return NotFound();

            }

            await productRepo.DeleteProductAsync(id);
            return NoContent();
        }

        private async Task<bool> ProductExists(int id)
        {
            var prod = await productRepo.GetProductByIdAsync(id);
            return prod != null;
        }*/


        private readonly GroceryStoreDbContext dbContext;
        public ProductController(GroceryStoreDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            var products = await dbContext.Products.ToListAsync();
            return Ok(products);
        }

        [HttpGet("{id:int}")]

        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            var product = await dbContext.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();

            }
            return Ok(product);
        }

        [HttpPost]
        public async Task<ActionResult<Product>> CreateProduct(ProductDTO productDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var productEntity = new Product
            {
                ProductName = productDTO.ProductName,
                Price= productDTO.Price,
                CategoryId= productDTO.CategoryId,
                SupplierId= productDTO.SupplierId,

            };


            dbContext.Products.Add(productEntity);
            await dbContext.SaveChangesAsync();
            return Ok(productEntity);
        }

        private async Task<bool> ProductExists(int id)
        {
            var prod = await dbContext.Products.FindAsync(id);
            return prod != null;
        }

        [HttpPut("{id:int}")]
       
        public async Task<IActionResult> UpdateProduct(int id, [FromBody ]ProductDTO productDTO)
        {
            if (id != productDTO.ProductId)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                /*var productEntity = new Product
                {
                    ProductName = productDTO.ProductName,
                    Price = productDTO.Price,
                    CategoryId = productDTO.CategoryId,
                    SupplierId = productDTO.SupplierId,

                };*/

                var prod = await dbContext.Products.FindAsync(id);
                if(prod != null)
                {
                    prod.ProductName = productDTO.ProductName;
                    prod.Price = productDTO.Price;
                    prod.CategoryId = productDTO.CategoryId;
                    prod.SupplierId = productDTO.SupplierId;

                    //dbContext.Entry(productDTO).State = EntityState.Modified;
                    await dbContext.SaveChangesAsync();
                    return Ok(prod);
                }
               
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await ProductExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return NoContent();
            


        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {

            var prod = await dbContext.Products.FindAsync(id);
            if (prod != null)
            {
                dbContext.Products.Remove(prod);
                await dbContext.SaveChangesAsync();
                return Ok(prod);
            }
            return NotFound();
            /*var prod = await dbContext.Products.FindAsync(id);
            if (prod != null)
            {

                await dbContext.Products.Remove(id);
                await dbContext.SaveChangesAsync();
                return NotFound();

            }

            return NoContent();*/
        }


    }
}
 