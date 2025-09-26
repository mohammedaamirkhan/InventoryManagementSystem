using Microsoft.Data.SqlClient;
using System.Data;
using System.Runtime.CompilerServices;

namespace WebApi
{
    public class DbContext
    {
        private readonly IConfiguration _configuration;
        private readonly string? _connectionString;

        public DbContext(IConfiguration configuration)
        {
            _configuration= configuration;
            _connectionString = _configuration.GetConnectionString("DbConnection");
        }

        public IDbConnection CreateConnection() => new SqlConnection(_connectionString);
    }
}
