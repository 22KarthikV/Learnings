using ECommerce.Products.API.Interfaces;
using ECommerce.Products.API.Models;
using ECommerce.Products.API.Models.DTO_s;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Products.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        //Inject the provider and instantiate it in the constructor
        private readonly IProductsProvider productsProvider;

        public ProductsController(IProductsProvider productsProvider)
        {
            this.productsProvider = productsProvider;
        }


        [HttpGet]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        //Get All Products
        public async Task<IActionResult> GetProductsAsync()
        {
            var result = await productsProvider.GetProductsAsync();
            if(result.IsSuccess)
            {
                return Ok(result.products);
            }
            return NotFound("Products Not found");

        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        //Get Product by ID
        public async Task<IActionResult> GetProductByIdAsync(int id)
        {
            var result = await productsProvider.GetProductByIdAsync(id);
            if(result.IsSuccess)
            {
                return Ok(result.product);

            }
            return NotFound("Product Not found");
        }


        [HttpPost]
        [ProducesResponseType(200)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> AddProductAsync([FromBody]Product product)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var result = await productsProvider.AddProductAsync(product);
            if(result.IsSuccess )
            {
                return Ok(result.productDto);
            }
            return StatusCode(500, "An error occurred while adding the product");
        }

        [HttpPut]
        [Route("{id:int}")]
        [ProducesResponseType(200)]
        public async Task<IActionResult> UpdateProductAsyn([FromBody] Product product, int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            if(product ==  null)
            {
                return BadRequest("Product is null");  
            }

            var updatedProduct = await productsProvider.UpdateProductAsync(product, id);
            if(updatedProduct.IsSuccess)
            {
                return Ok(updatedProduct.productsDto);
            }
            return NotFound(id);

        }

    }
}
