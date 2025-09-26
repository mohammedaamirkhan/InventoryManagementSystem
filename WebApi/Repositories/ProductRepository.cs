using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
using WebApi.Models;
using WebApi.Repositories.Interface;

namespace WebApi.Repositories
{
    public class ProductRepository(DbContext dbContext,
                                   ILogger<ProductRepository> logger) : IProductRepository
    {
        private readonly DbContext _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        private readonly ILogger<ProductRepository> _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        public async Task CreateProduct(Product product)
        {
            try
            {
                using var connection = _dbContext.CreateConnection();
                if (connection != null)
                {
                    await connection.ExecuteAsync("", product, commandType: CommandType.StoredProcedure);
                }
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error occured in sql when creating new Product: {Product}", product);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occured when creating new Product: {Product}", product);
                throw;
            }
        }

        public async Task DeleteProduct(int id)
        {
            try
            {
                using var connection = _dbContext.CreateConnection();
                if (connection != null)
                {
                    var param = new DynamicParameters();
                    param.Add("id", id, DbType.Int32, ParameterDirection.Input);
                    await connection.ExecuteAsync("", param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error occured in sql when deleting Product for Id: {ID}", id);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occured when deleting Product for Id: {ID}", id);
                throw;
            }
        }

        public async Task<List<Product>> GetAllProducts()
        {
            try
            {
                using var connection = _dbContext.CreateConnection();
                var result = new List<Product>();

                if (connection != null)
                {
                    result = await connection.QueryAsync<Product>("", commandType: CommandType.StoredProcedure) as List<Product>;
                }

                return [.. result ?? []];
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error occured in sql when retriving all records");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occured when retriving all records");
                throw;
            }
        }

        public async Task<Product> GetProductById(int id)
        {
            try
            {
                using var connection = _dbContext.CreateConnection();
                var result = new Product();

                if (connection != null)
                {
                    result = await connection.ExecuteScalarAsync<Product>("", commandType: CommandType.StoredProcedure) ?? null;
                }

                return result;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error occured in sql when retriving Product for Id: {ID}", id);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occured when retriving Product for Id: {ID}", id);
                throw;
            }
        }

        public async Task UpdateProduct(Product product)
        {
            try
            {
                using var connection = _dbContext.CreateConnection();
                if (connection != null)
                {
                    await connection.ExecuteAsync("", product, commandType: CommandType.StoredProcedure);
                }
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error occured in sql when updating Product: {Product}", product);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occured updating Product: {Product}", product);
                throw;
            }
        }
    }
}
