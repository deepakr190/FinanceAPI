using Microsoft.Data.SqlClient;

namespace FinanceCore.Data
{
    public class DbConnectionFactory
    {
        private readonly string _connectionString;

        public DbConnectionFactory(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public SqlConnection CreateConnection() => new SqlConnection(_connectionString);
    }
}
