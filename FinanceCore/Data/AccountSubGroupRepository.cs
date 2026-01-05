using FinanceCore.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace FinanceCore.Data
{
    public class AccountSubGroupRepository
    {
        private readonly SqlHelper _sql;

        public AccountSubGroupRepository(SqlHelper sql)
        {
            _sql = sql;
        }

        /* =========================
           CREATE
           ========================= */
        public async Task CreateAsync(AccountSubGroupDto dto)
        {
            await _sql.ExecuteNonQueryAsync(
                "sp_AccountSubGroups_CRUD",
                new SqlParameter("@Action", SqlDbType.NVarChar) { Value = "INSERT" },
                new SqlParameter("@UserId", SqlDbType.UniqueIdentifier) { Value = dto.UserId },
                new SqlParameter("@AccountGroupId", SqlDbType.UniqueIdentifier) { Value = dto.AccountGroupId },
                new SqlParameter("@Name", SqlDbType.NVarChar, 100) { Value = dto.Name },
                new SqlParameter("@Code", SqlDbType.NVarChar, 50) { Value = dto.Code },
                new SqlParameter("@Description", SqlDbType.NVarChar, 300)
                {
                    Value = (object?)dto.Description ?? DBNull.Value
                },
                new SqlParameter("@DisplayOrder", SqlDbType.Int)
                {
                    Value = (object?)dto.DisplayOrder ?? DBNull.Value
                }
            );
        }

        /* =========================
           GET ALL
           ========================= */
        public async Task<IEnumerable<AccountSubGroupDto>> GetAllAsync(Guid userId)
        {
            List<AccountSubGroupDto> list = new();

            using SqlDataReader dr = await _sql.ExecuteReaderAsync(
                "sp_AccountSubGroups_CRUD",
                new SqlParameter("@Action", SqlDbType.NVarChar) { Value = "GET" },
                new SqlParameter("@UserId", SqlDbType.UniqueIdentifier) { Value = userId }
            );

            while (await dr.ReadAsync())
            {
                list.Add(new AccountSubGroupDto
                {
                    Id = dr.GetGuid(0),
                    Name = dr.GetString(1),
                    Code = dr.GetString(2),
                    Description = dr.IsDBNull(3) ? null : dr.GetString(3),
                    DisplayOrder = dr.IsDBNull(4) ? null : dr.GetInt32(4),
                    AccountGroupName = dr.GetString(5),
                    AccountGroupCode = dr.GetString(6)
                });
            }

            return list;
        }

        /* =========================
           GET BY ID
           ========================= */
        public async Task<AccountSubGroupDto?> GetByIdAsync(Guid userId, Guid id)
        {
            using SqlDataReader dr = await _sql.ExecuteReaderAsync(
                "sp_AccountSubGroups_CRUD",
                new SqlParameter("@Action", SqlDbType.NVarChar) { Value = "GETBYID" },
                new SqlParameter("@UserId", SqlDbType.UniqueIdentifier) { Value = userId },
                new SqlParameter("@Id", SqlDbType.UniqueIdentifier) { Value = id }
            );

            if (!await dr.ReadAsync())
                return null;

            return new AccountSubGroupDto
            {
                Id = dr.GetGuid(0),
                AccountGroupId = dr.GetGuid(1),
                Name = dr.GetString(2),
                Code = dr.GetString(3),
                Description = dr.IsDBNull(4) ? null : dr.GetString(4),
                DisplayOrder = dr.IsDBNull(5) ? null : dr.GetInt32(5)
            };
        }

        /* =========================
           UPDATE
           ========================= */
        public async Task UpdateAsync(AccountSubGroupDto dto)
        {
            await _sql.ExecuteNonQueryAsync(
                "sp_AccountSubGroups_CRUD",
                new SqlParameter("@Action", SqlDbType.NVarChar) { Value = "UPDATE" },
                new SqlParameter("@UserId", SqlDbType.UniqueIdentifier) { Value = dto.UserId },
                new SqlParameter("@Id", SqlDbType.UniqueIdentifier) { Value = dto.Id },
                new SqlParameter("@Name", SqlDbType.NVarChar, 100) { Value = dto.Name },
                new SqlParameter("@Description", SqlDbType.NVarChar, 300)
                {
                    Value = (object?)dto.Description ?? DBNull.Value
                },
                new SqlParameter("@DisplayOrder", SqlDbType.Int)
                {
                    Value = (object?)dto.DisplayOrder ?? DBNull.Value
                }
            );
        }

        /* =========================
           DELETE
           ========================= */
        public async Task DeleteAsync(Guid userId, Guid id)
        {
            await _sql.ExecuteNonQueryAsync(
                "sp_AccountSubGroups_CRUD",
                new SqlParameter("@Action", SqlDbType.NVarChar) { Value = "DELETE" },
                new SqlParameter("@UserId", SqlDbType.UniqueIdentifier) { Value = userId },
                new SqlParameter("@Id", SqlDbType.UniqueIdentifier) { Value = id }
            );
        }
    }
}
