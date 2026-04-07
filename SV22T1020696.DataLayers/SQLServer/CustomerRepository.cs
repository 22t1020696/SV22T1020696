using SV22T1020696.DataLayers.Interfaces;
using SV22T1020696.Models.Common;
using SV22T1020696.Models.Partner;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;

namespace SV22T1020696.DataLayers.SQLServer
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly string _connectionString;

        public CustomerRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<int> AddAsync(Customer data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"INSERT INTO Customers
                   (CustomerName, ContactName, Province, Address, Phone, Email, Password, IsLocked)
                   VALUES
                   (@CustomerName, @ContactName, @Province, @Address, @Phone, @Email, @Password, @IsLocked);
                   SELECT CAST(SCOPE_IDENTITY() as int);";

            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"DELETE FROM Customers
                           WHERE CustomerID = @id";

            int rows = await connection.ExecuteAsync(sql, new { id });

            return rows > 0;
        }

        public async Task<Customer?> GetAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT *
                           FROM Customers
                           WHERE CustomerID = @id";

            return await connection.QueryFirstOrDefaultAsync<Customer>(sql, new { id });
        }

        public async Task<bool> UpdateAsync(Customer data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"UPDATE Customers
                           SET CustomerName = @CustomerName,
                               ContactName = @ContactName,
                               Province = @Province,
                               Address = @Address,
                               Phone = @Phone,
                               Email = @Email,
                               IsLocked = @IsLocked
                           WHERE CustomerID = @CustomerID";

            int rows = await connection.ExecuteAsync(sql, data);

            return rows > 0;
        }

        public async Task<bool> IsUsedAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT COUNT(*)
                           FROM Orders
                           WHERE CustomerID = @id";

            int count = await connection.ExecuteScalarAsync<int>(sql, new { id });

            return count > 0;
        }

        public async Task<PagedResult<Customer>> ListAsync(PaginationSearchInput input)
        {
            using var connection = new SqlConnection(_connectionString);

            string where = "";

            if (!string.IsNullOrWhiteSpace(input.SearchValue))
            {
                where = @"WHERE CustomerName LIKE @SearchValue
                          OR ContactName LIKE @SearchValue
                          OR Phone LIKE @SearchValue
                          OR Email LIKE @SearchValue";
            }

            string countSql = $"SELECT COUNT(*) FROM Customers {where}";

            int rowCount = await connection.ExecuteScalarAsync<int>(countSql, new
            {
                SearchValue = $"%{input.SearchValue}%"
            });

            string dataSql = $@"
                SELECT *
                FROM Customers
                {where}
                ORDER BY CustomerName
                OFFSET @Offset ROWS
                FETCH NEXT @PageSize ROWS ONLY";

            var data = await connection.QueryAsync<Customer>(dataSql, new
            {
                SearchValue = $"%{input.SearchValue}%",
                Offset = input.Offset,
                PageSize = input.PageSize
            });

            return new PagedResult<Customer>
            {
                Page = input.Page,
                PageSize = input.PageSize,
                RowCount = rowCount,
                DataItems = data.ToList()
            };
        }

        public async Task<bool> ValidateEmailAsync(string email, int id = 0)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql;

            if (id == 0)
            {
                sql = @"SELECT COUNT(*)
                        FROM Customers
                        WHERE Email = @email";
            }
            else
            {
                sql = @"SELECT COUNT(*)
                        FROM Customers
                        WHERE Email = @email AND CustomerID <> @id";
            }

            int count = await connection.ExecuteScalarAsync<int>(sql, new { email, id });

            return count == 0;
        }
        public async Task<bool> ChangePasswordAsync(int customerID, string newPassword)
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = @"UPDATE Customers 
                   SET Password = @newPassword 
                   WHERE CustomerID = @customerID";

            // Dùng Dapper để thực thi cho nhanh và sạch code
            int rows = await connection.ExecuteAsync(sql, new { customerID, newPassword });
            return rows > 0;
        }
        public async Task<Customer?> GetByEmailAndPasswordAsync(string email, string password)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT *
                   FROM Customers
                   WHERE Email = @email AND Password = @password AND IsLocked = 0";

            return await connection.QueryFirstOrDefaultAsync<Customer>(sql, new { email, password });
        }
    }
}
