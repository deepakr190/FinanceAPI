using FinanceCore.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace FinanceCore.Data
{
    public class AccountGroupRepository
    {
        private readonly SqlHelper _sql;

        public AccountGroupRepository(SqlHelper sql)
        {
            _sql = sql;
        }

        public async Task<IEnumerable<AccountGroupDto>> GetAllAsync(Guid userId)
        {
            List<AccountGroupDto> list = new();

            using SqlDataReader dr = await _sql.ExecuteReaderAsync(
                "sp_AccountGroups_CRUD",
                new SqlParameter("@Action", "GET"),
                new SqlParameter("@UserId", userId)
            );

            while (await dr.ReadAsync())
            {
                list.Add(new AccountGroupDto
                {
                    Id = dr.GetGuid(0),
                    Name = dr.GetString(1),
                    Code = dr.GetString(2),
                    Description = dr.IsDBNull(3) ? null : dr.GetString(3),
                    DisplayOrder = dr.IsDBNull(4) ? null : dr.GetInt32(4)
                });
            }

            return list;
        }

        public async Task CreateAsync(AccountGroupDto dto)
        {
            await _sql.ExecuteNonQueryAsync(
                "sp_AccountGroups_CRUD",
                new SqlParameter("@Action", "INSERT"),
                new SqlParameter("@UserId", dto.UserId),
                new SqlParameter("@Name", dto.Name),
                new SqlParameter("@Code", dto.Code),
                new SqlParameter("@Description", (object?)dto.Description ?? DBNull.Value),
                new SqlParameter("@DisplayOrder", (object?)dto.DisplayOrder ?? DBNull.Value)
            );
        }

        public async Task UpdateAsync(AccountGroupDto dto)
        {
            await _sql.ExecuteNonQueryAsync(
                "sp_AccountGroups_CRUD",
                new SqlParameter("@Action", "UPDATE"),
                new SqlParameter("@UserId", dto.UserId),
                new SqlParameter("@Id", dto.Id),
                new SqlParameter("@Name", dto.Name),
                new SqlParameter("@Description", (object?)dto.Description ?? DBNull.Value),
                new SqlParameter("@DisplayOrder", (object?)dto.DisplayOrder ?? DBNull.Value)
            );
        }

        public async Task DeleteAsync(Guid userId, Guid id)
        {
            await _sql.ExecuteNonQueryAsync(
                "sp_AccountGroups_CRUD",
                new SqlParameter("@Action", "DELETE"),
                new SqlParameter("@UserId", userId),
                new SqlParameter("@Id", id)
            );
        }
    }
}
