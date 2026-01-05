using FinanceCore.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace FinanceCore.Data
{
    public class LedgerAccountRepository
    {
        private readonly SqlHelper _sql;

        public LedgerAccountRepository(SqlHelper sql)
        {
            _sql = sql;
        }

        /* =========================
           CREATE
           ========================= */
        public async Task CreateAsync(LedgerAccountDto dto)
        {
            await _sql.ExecuteNonQueryAsync(
                "sp_LedgerAccounts_CRUD",
                new SqlParameter("@Action", SqlDbType.NVarChar) { Value = "INSERT" },
                new SqlParameter("@UserId", SqlDbType.UniqueIdentifier) { Value = dto.UserId },
                new SqlParameter("@Name", SqlDbType.NVarChar, 200) { Value = dto.Name },
                new SqlParameter("@Code", SqlDbType.NVarChar, 50) { Value = dto.Code },
                new SqlParameter("@AccountGroup", SqlDbType.NVarChar, 50) { Value = dto.AccountGroup },
                new SqlParameter("@SubGroup", SqlDbType.NVarChar, 50) { Value = dto.SubGroup },
                new SqlParameter("@OpeningBalance", SqlDbType.Decimal) { Value = dto.OpeningBalance },
                new SqlParameter("@IsBankAccount", SqlDbType.Bit) { Value = dto.IsBankAccount }
            );
        }

        /* =========================
           GET ALL
           ========================= */
        public async Task<IEnumerable<LedgerAccountDto>> GetAllAsync(Guid userId)
        {
            List<LedgerAccountDto> list = new();

            using SqlDataReader dr = await _sql.ExecuteReaderAsync(
                "sp_LedgerAccounts_CRUD",
                new SqlParameter("@Action", SqlDbType.NVarChar) { Value = "GET" },
                new SqlParameter("@UserId", SqlDbType.UniqueIdentifier) { Value = userId }
            );

            while (await dr.ReadAsync())
            {
                list.Add(new LedgerAccountDto
                {
                    Id = dr.GetGuid(0),
                    UserId = dr.GetGuid(1),
                    Name = dr.GetString(2),
                    Code = dr.GetString(3),
                    AccountGroup = dr.GetString(4),
                    SubGroup = dr.GetString(5),
                    OpeningBalance = dr.GetDecimal(6),
                    CurrentBalance = dr.GetDecimal(7),
                    IsBankAccount = dr.GetBoolean(8)
                });
            }

            return list;
        }

        /* =========================
           GET BY ID
           ========================= */
        public async Task<LedgerAccountDto?> GetByIdAsync(Guid userId, Guid id)
        {
            using SqlDataReader dr = await _sql.ExecuteReaderAsync(
                "sp_LedgerAccounts_CRUD",
                new SqlParameter("@Action", SqlDbType.NVarChar) { Value = "GETBYID" },
                new SqlParameter("@UserId", SqlDbType.UniqueIdentifier) { Value = userId },
                new SqlParameter("@Id", SqlDbType.UniqueIdentifier) { Value = id }
            );

            if (!await dr.ReadAsync())
                return null;

            return new LedgerAccountDto
            {
                Id = dr.GetGuid(0),
                UserId = dr.GetGuid(1),
                Name = dr.GetString(2),
                Code = dr.GetString(3),
                AccountGroup = dr.GetString(4),
                SubGroup = dr.GetString(5),
                OpeningBalance = dr.GetDecimal(6),
                CurrentBalance = dr.GetDecimal(7),
                IsBankAccount = dr.GetBoolean(8)
            };
        }

        /* =========================
           UPDATE
           ========================= */
        public async Task UpdateAsync(LedgerAccountDto dto)
        {
            await _sql.ExecuteNonQueryAsync(
                "sp_LedgerAccounts_CRUD",
                new SqlParameter("@Action", SqlDbType.NVarChar) { Value = "UPDATE" },
                new SqlParameter("@UserId", SqlDbType.UniqueIdentifier) { Value = dto.UserId },
                new SqlParameter("@Id", SqlDbType.UniqueIdentifier) { Value = dto.Id },
                new SqlParameter("@Name", SqlDbType.NVarChar, 200) { Value = dto.Name },
                new SqlParameter("@AccountGroup", SqlDbType.NVarChar, 50) { Value = dto.AccountGroup },
                new SqlParameter("@SubGroup", SqlDbType.NVarChar, 50) { Value = dto.SubGroup },
                new SqlParameter("@IsBankAccount", SqlDbType.Bit) { Value = dto.IsBankAccount }
            );
        }

        /* =========================
           DELETE
           ========================= */
        public async Task DeleteAsync(Guid userId, Guid id)
        {
            await _sql.ExecuteNonQueryAsync(
                "sp_LedgerAccounts_CRUD",
                new SqlParameter("@Action", SqlDbType.NVarChar) { Value = "DELETE" },
                new SqlParameter("@UserId", SqlDbType.UniqueIdentifier) { Value = userId },
                new SqlParameter("@Id", SqlDbType.UniqueIdentifier) { Value = id }
            );
        }
    }
}
