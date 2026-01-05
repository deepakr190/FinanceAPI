using Microsoft.Data.SqlClient;
using System.Data;

namespace FinanceCore.Data
{
    public class SqlHelper
    {
        private readonly string _connectionString;

        public SqlHelper(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        private SqlConnection CreateConnection()
            => new SqlConnection(_connectionString);

        public async Task<int> ExecuteNonQueryAsync(
            string storedProcedure,
            params SqlParameter[] parameters)
        {
            using SqlConnection conn = CreateConnection();
            using SqlCommand cmd = CreateCommand(conn, storedProcedure, parameters);

            await conn.OpenAsync();
            return await cmd.ExecuteNonQueryAsync();
        }

        public async Task<SqlDataReader> ExecuteReaderAsync(
            string storedProcedure,
            params SqlParameter[] parameters)
        {
            SqlConnection conn = CreateConnection();
            SqlCommand cmd = CreateCommand(conn, storedProcedure, parameters);

            await conn.OpenAsync();
            return await cmd.ExecuteReaderAsync(CommandBehavior.CloseConnection);
        }

        private static SqlCommand CreateCommand(
            SqlConnection conn,
            string storedProcedure,
            SqlParameter[] parameters)
        {
            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = storedProcedure;
            cmd.CommandType = CommandType.StoredProcedure;

            if (parameters != null && parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);

            return cmd;
        }
    }
}
