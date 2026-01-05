using FinanceCore.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace FinanceCore.Data
{
    public class CurrencyRepository
    {
        private readonly SqlHelper _sql;

        public CurrencyRepository(SqlHelper sql)
        {
            _sql = sql;
        }

        /* =========================
           CREATE
           ========================= */
        public async Task CreateAsync(CurrencyDto dto)
        {
            await _sql.ExecuteNonQueryAsync(
                "sp_Currencies_CRUD",
                new SqlParameter("@Action", SqlDbType.NVarChar) { Value = "INSERT" },
                new SqlParameter("@UserId", SqlDbType.UniqueIdentifier) { Value = dto.UserId },
                new SqlParameter("@Code", SqlDbType.NVarChar, 10) { Value = dto.Code },
                new SqlParameter("@Name", SqlDbType.NVarChar, 50) { Value = dto.Name },
                new SqlParameter("@Symbol", SqlDbType.NVarChar, 10) { Value = dto.Symbol },
                new SqlParameter("@IsBase", SqlDbType.Bit) { Value = dto.IsBase }
            );
        }

        /* =========================
           GET ALL
           ========================= */
        public async Task<IEnumerable<CurrencyDto>> GetAllAsync(Guid userId)
        {
            List<CurrencyDto> list = new();

            using SqlDataReader dr = await _sql.ExecuteReaderAsync(
                "sp_Currencies_CRUD",
                new SqlParameter("@Action", SqlDbType.NVarChar) { Value = "GET" },
                new SqlParameter("@UserId", SqlDbType.UniqueIdentifier) { Value = userId }
            );

            while (await dr.ReadAsync())
            {
                list.Add(new CurrencyDto
                {
                    Id = dr.GetGuid(0),
                    Code = dr.GetString(1),
                    Name = dr.GetString(2),
                    Symbol = dr.GetString(3),
                    IsBase = dr.GetBoolean(4)
                });
            }

            return list;
        }

        /* =========================
           GET BY ID
           ========================= */
        public async Task<CurrencyDto?> GetByIdAsync(Guid userId, Guid id)
        {
            using SqlDataReader dr = await _sql.ExecuteReaderAsync(
                "sp_Currencies_CRUD",
                new SqlParameter("@Action", SqlDbType.NVarChar) { Value = "GETBYID" },
                new SqlParameter("@UserId", SqlDbType.UniqueIdentifier) { Value = userId },
                new SqlParameter("@Id", SqlDbType.UniqueIdentifier) { Value = id }
            );

            if (!await dr.ReadAsync())
                return null;

            return new CurrencyDto
            {
                Id = dr.GetGuid(0),
                Code = dr.GetString(1),
                Name = dr.GetString(2),
                Symbol = dr.GetString(3),
                IsBase = dr.GetBoolean(4)
            };
        }

        /* =========================
           UPDATE
           ========================= */
        public async Task UpdateAsync(CurrencyDto dto)
        {
            await _sql.ExecuteNonQueryAsync(
                "sp_Currencies_CRUD",
                new SqlParameter("@Action", SqlDbType.NVarChar) { Value = "UPDATE" },
                new SqlParameter("@UserId", SqlDbType.UniqueIdentifier) { Value = dto.UserId },
                new SqlParameter("@Id", SqlDbType.UniqueIdentifier) { Value = dto.Id },
                new SqlParameter("@Name", SqlDbType.NVarChar, 50) { Value = dto.Name },
                new SqlParameter("@Symbol", SqlDbType.NVarChar, 10) { Value = dto.Symbol },
                new SqlParameter("@IsBase", SqlDbType.Bit) { Value = dto.IsBase }
            );
        }

        /* =========================
           SET BASE CURRENCY
           ========================= */
        public async Task SetBaseAsync(Guid userId, Guid id)
        {
            await _sql.ExecuteNonQueryAsync(
                "sp_Currencies_CRUD",
                new SqlParameter("@Action", SqlDbType.NVarChar) { Value = "SETBASE" },
                new SqlParameter("@UserId", SqlDbType.UniqueIdentifier) { Value = userId },
                new SqlParameter("@Id", SqlDbType.UniqueIdentifier) { Value = id }
            );
        }

        /* =========================
           DELETE
           ========================= */
        public async Task DeleteAsync(Guid userId, Guid id)
        {
            await _sql.ExecuteNonQueryAsync(
                "sp_Currencies_CRUD",
                new SqlParameter("@Action", SqlDbType.NVarChar) { Value = "DELETE" },
                new SqlParameter("@UserId", SqlDbType.UniqueIdentifier) { Value = userId },
                new SqlParameter("@Id", SqlDbType.UniqueIdentifier) { Value = id }
            );
        }
    }
}
