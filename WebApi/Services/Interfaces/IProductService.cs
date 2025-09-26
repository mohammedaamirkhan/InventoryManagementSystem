using WebApi.Models;

namespace WebApi.Services.Interfaces
{
    public interface IProductService
    {
        public Task<List<Product>> GetAllProducts();
        public Task<Product> GetProductById(int id);
        public Task CreateProduct(Product product);
        public Task UpdateProduct(Product product);
        public Task DeleteProduct(int id);
    }
}
