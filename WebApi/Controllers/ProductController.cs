using Microsoft.AspNetCore.Mvc;
using WebApi.Models;
using WebApi.Services.Interfaces;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController(IProductService productService) :ControllerBase
    {
        private readonly IProductService _productService = productService;

        [HttpGet("healthCheckAPI")]
        public IActionResult HealthCheckApi()
        {
            return Ok("Product API is working");
        }

        [HttpGet("getAllProducts")]
        public async Task<IActionResult> GetAllProducts()
        {
            try
            {
                var products = await _productService.GetAllProducts();
                return Ok(products);
            }
            catch (Exception ex) 
            {
                return StatusCode(500,ex.Message);
            }
        }

        [HttpPost("createProduct")]
        public async Task<IActionResult> CreateProduct(Product product)
        {
            try
            {
                await _productService.CreateProduct(product);
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500,ex.Message);
            }
        }
    }
}
