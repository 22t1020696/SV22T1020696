using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020696.DataLayers.Interfaces;
using SV22T1020696.Models.Common;
using SV22T1020696.Models.HR;
using SV22T1020696.Models.Security;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SV22T1020696.DataLayers.SQLServer
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly string _connectionString;

        public EmployeeRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<int> AddAsync(Employee data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"INSERT INTO Employees
                           (FullName, BirthDate, Address, Phone, Email, Photo, IsWorking)
                           VALUES
                           (@FullName, @BirthDate, @Address, @Phone, @Email, @Photo, @IsWorking);
                           SELECT CAST(SCOPE_IDENTITY() as int);";

            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"DELETE FROM Employees
                           WHERE EmployeeID = @id";

            int rows = await connection.ExecuteAsync(sql, new { id });

            return rows > 0;
        }

        public async Task<Employee?> GetAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT *
                           FROM Employees
                           WHERE EmployeeID = @id";

            return await connection.QueryFirstOrDefaultAsync<Employee>(sql, new { id });
        }

        public async Task<bool> UpdateAsync(Employee data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"UPDATE Employees
                           SET FullName = @FullName,
                               BirthDate = @BirthDate,
                               Address = @Address,
                               Phone = @Phone,
                               Email = @Email,
                               Photo = @Photo,
                               IsWorking = @IsWorking
                           WHERE EmployeeID = @EmployeeID";

            int rows = await connection.ExecuteAsync(sql, data);

            return rows > 0;
        }

        public async Task<bool> IsUsedAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT COUNT(*)
                           FROM Orders
                           WHERE EmployeeID = @id";

            int count = await connection.ExecuteScalarAsync<int>(sql, new { id });

            return count > 0;
        }

        public async Task<PagedResult<Employee>> ListAsync(PaginationSearchInput input)
        {
            using var connection = new SqlConnection(_connectionString);

            string where = "";

            if (!string.IsNullOrWhiteSpace(input.SearchValue))
            {
                where = @"WHERE FullName LIKE @SearchValue
                          OR Phone LIKE @SearchValue
                          OR Email LIKE @SearchValue";
            }

            string countSql = $"SELECT COUNT(*) FROM Employees {where}";

            int rowCount = await connection.ExecuteScalarAsync<int>(countSql, new
            {
                SearchValue = $"%{input.SearchValue}%"
            });

            string dataSql = $@"
                SELECT *
                FROM Employees
                {where}
                ORDER BY FullName
                OFFSET @Offset ROWS
                FETCH NEXT @PageSize ROWS ONLY";

            var data = await connection.QueryAsync<Employee>(dataSql, new
            {
                SearchValue = $"%{input.SearchValue}%",
                Offset = input.Offset,
                PageSize = input.PageSize
            });

            return new PagedResult<Employee>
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
                        FROM Employees
                        WHERE Email = @email";
            }
            else
            {
                sql = @"SELECT COUNT(*)
                        FROM Employees
                        WHERE Email = @email AND EmployeeID <> @id";
            }

            int count = await connection.ExecuteScalarAsync<int>(sql, new { email, id });

            return count == 0;
        }
        public async Task<bool> ChangePasswordAsync(int employeeID, string newPassword)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string sql = @"UPDATE Employees 
                       SET Password = @Password 
                       WHERE EmployeeID = @EmployeeID";

                var cmd = new SqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("@Password", newPassword);
                cmd.Parameters.AddWithValue("@EmployeeID", employeeID);

                int rows = await cmd.ExecuteNonQueryAsync();
                return rows > 0;
            }
        }
        public async Task<bool> UpdateRolesAsync(int employeeID, List<string> roles)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // 1. XÓA TOÀN BỘ ROLE CŨ
                        var deleteCmd = new SqlCommand(@"
                    DELETE FROM EmployeeRoles
                    WHERE EmployeeID = @EmployeeID
                ", connection, transaction);

                        deleteCmd.Parameters.AddWithValue("@EmployeeID", employeeID);
                        await deleteCmd.ExecuteNonQueryAsync();

                        // 2. THÊM ROLE MỚI
                        if (roles != null && roles.Count > 0)
                        {
                            foreach (var roleID in roles)
                            {
                                var insertCmd = new SqlCommand(@"
                            INSERT INTO EmployeeRoles(EmployeeID, RoleID)
                            VALUES(@EmployeeID, @RoleID)
                        ", connection, transaction);

                                insertCmd.Parameters.AddWithValue("@EmployeeID", employeeID);
                                insertCmd.Parameters.AddWithValue("@RoleID", roleID);

                                await insertCmd.ExecuteNonQueryAsync();
                            }
                        }

                        // 3. COMMIT
                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        return false;
                    }
                }
            }
        }
        public async Task<List<Role>> GetAllRolesAsync()
        {
            var list = new List<Role>();

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                var cmd = new SqlCommand("SELECT * FROM Roles", connection);
                var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    list.Add(new Role
                    {
                        RoleID = reader["RoleID"].ToString(),
                        RoleName = reader["RoleName"].ToString(),
                        Description = reader["Description"].ToString()
                    });
                }
            }

            return list;
        }
        public async Task<List<string>> GetRolesOfEmployeeAsync(int employeeID)
        {
            var list = new List<string>();

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                var cmd = new SqlCommand(@"
            SELECT RoleID
            FROM EmployeeRoles
            WHERE EmployeeID = @EmployeeID
        ", connection);

                cmd.Parameters.AddWithValue("@EmployeeID", employeeID);

                var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    list.Add(reader["RoleID"].ToString());
                }
            }

            return list;
        }
        public async Task<UserAccount?> AuthorizeAsync(string email, string hashedPassword)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            // Lấy thông tin nhân viên
            var cmd = new SqlCommand(@"
                SELECT EmployeeID, FullName, Email, Photo
                FROM Employees
                WHERE Email = @Email AND Password = @Password
            ", connection);

            cmd.Parameters.AddWithValue("@Email", email.Trim());
            cmd.Parameters.AddWithValue("@Password", hashedPassword.Trim());

            using var reader = await cmd.ExecuteReaderAsync();
            if (!reader.HasRows) return null;

            await reader.ReadAsync();

            var user = new UserAccount()
            {
                UserId = reader["EmployeeID"].ToString()!,
                UserName = reader["Email"].ToString()!,
                DisplayName = reader["FullName"].ToString()!,
                Email = reader["Email"].ToString()!,
                Photo = reader["Photo"]?.ToString() ?? "nophoto.png"
            };

            reader.Close();

            // Lấy role
            var roleCmd = new SqlCommand(@"
                SELECT r.RoleName
                FROM EmployeeRoles er
                JOIN Roles r ON er.RoleID = r.RoleID
                WHERE er.EmployeeID = @EmployeeID
            ", connection);

            roleCmd.Parameters.AddWithValue("@EmployeeID", int.Parse(user.UserId));
            var roleReader = await roleCmd.ExecuteReaderAsync();

            var roles = new List<string>();
            while (await roleReader.ReadAsync())
            {
                roles.Add(roleReader["RoleName"].ToString()!);
            }

            user.RoleNames = string.Join(",", roles);
            return user;
        }
    }
}
