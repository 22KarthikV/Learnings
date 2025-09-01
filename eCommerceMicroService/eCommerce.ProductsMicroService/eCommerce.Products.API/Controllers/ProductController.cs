using eCommerce.Products.Core.Contracts.Services;
using eCommerce.Products.Core.DTOs.RequestDTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.Products.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        /// <summary>
        /// Endpoint to Get all Products
        /// </summary>
        /// <returns></returns>
        [HttpGet("getAllProducts")]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await _productService.GetAllProductsAsync();
            if (products == null)
            {
                return BadRequest("Could not get products");
            }
            return Ok(products.ToList());
        }
        /// <summary>
        /// End point to get products by name
        /// </summary>
        /// <param name="searchName"></param>
        /// <returns></returns>
        [HttpGet("getProductsByName")]
        public async Task<IActionResult> GetProductsByName(string searchName)
        {
            var products = await _productService.GetProductsByNameAsync(searchName);
            if (products == null)
            {
                return BadRequest($"No products found with {searchName}");
            }
            return Ok(products.ToList());
        }


        /// <summary>
        /// Endpoint to get the product details by ProjectId
        /// </summary>
        /// <param name="productId"></param>
        /// <returns></returns>
        [HttpGet("getProductsById{productId}")]
        public async Task<IActionResult> GetProductById(string productId)
        {
            var product = await _productService.GetProductByIdAsync(productId);
            if (product == null)
            {
                return BadRequest($"No product found with {productId}");
            }
            return Ok(product);
        }

        /// <summary>
        /// Endpoint to add Product
        /// </summary>
        /// <param name="productCreate"></param>
        /// <returns></returns>
        [HttpPost("addProduct")]
        public async Task<IActionResult> AddProduct(ProductCreateRequestDTO productCreate)
        {
            var product = await _productService.CreateProductAsync(productCreate);
            if(product == null)
            {
                return BadRequest("Product not created");
            }

            return Ok(product);
        }

        /// <summary>
        /// Endpoint to update Product
        /// </summary>
        /// <param name="productId"></param>
        /// <param name="productUpdate"></param>
        /// <returns></returns>
        [HttpPut("updateProduct")]
        public async Task<IActionResult> UpdateProduct(string productId, ProductUpdateRequestDTO productUpdate)
        {
            var updatedProduct = await _productService.UpdateProductByIdAsync(productId, productUpdate);
            if(updatedProduct == null)
            {
                return BadRequest($"The product with productId {productId} cannot be updated");
            }
            return Ok(updatedProduct);
        }

        /// <summary>
        /// End point to update the product stock
        /// </summary>
        /// <param name="productId"></param>
        /// <param name="inStock"></param>
        /// <returns></returns>
        [HttpPut("updateProductStock")]
        public async Task<IActionResult> UpdateProductStock(string productId , bool inStock)
        {
            var updatedProuctStock = await _productService.UpdateProductInStockAsync(productId, inStock);
            if(updatedProuctStock == null)
            {
                return BadRequest($"Failed to update the stock status of the product to {inStock}");
            }
            return Accepted(updatedProuctStock);
        }


        

        [HttpDelete("deleteProduct{productId}")]
        public async Task<IActionResult> DeleteProduct(string productId)
        {
            var deleted = await _productService.DeleteProduct(productId);
            if(deleted == null)
            {
                return BadRequest("Product could not be deleted.");
            }
            return Ok(deleted);
        }

    }
}
