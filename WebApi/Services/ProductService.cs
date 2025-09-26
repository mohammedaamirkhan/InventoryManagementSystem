using WebApi.Models;
using WebApi.Repositories.Interface;
using WebApi.Services.Interfaces;

namespace WebApi.Services
{
    public class ProductService(IProductRepository productRepository,
                                ILogger<ProductService> logger)  : IProductService
    {
        private readonly IProductRepository _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
        private readonly ILogger<ProductService> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        public async Task CreateProduct(Product product)
        {
            try
            {
                await _productRepository.CreateProduct(product);
            }
            catch (Exception ex)
            {
                _logger.LogInformation(ex, "Exception occured");
                throw;
            }
        }

        public async Task DeleteProduct(int id)
        {
            try
            {
                await _productRepository.DeleteProduct(id);
            }
            catch (Exception ex)
            {
                _logger.LogInformation(ex, "Exception occured");
                throw;
            }
        }

        public async Task<List<Product>> GetAllProducts()
        {
            try
            {
                return await _productRepository.GetAllProducts();
            }
            catch (Exception ex)
            {
                _logger.LogInformation(ex, "Exception occured");
                throw;
            }
        }

        public async Task<Product> GetProductById(int id)
        {
            try
            {
                return await _productRepository.GetProductById(id);
            }
            catch (Exception ex)
            {
                _logger.LogInformation(ex, "Exception occured");
                throw;
            }
        }

        public async Task UpdateProduct(Product product)
        {
            try
            {
                await _productRepository.UpdateProduct(product);
            }
            catch (Exception ex)
            {
                _logger.LogInformation(ex, "Exception occured");
                throw;
            }
        }
    }
}
