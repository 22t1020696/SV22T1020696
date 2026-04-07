using SV22T1020696.Models.HR;
using SV22T1020696.Models.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SV22T1020696.DataLayers.Interfaces
{
    /// <summary>
    /// Định nghĩa các phép xử lý dữ liệu trên Employee
    /// </summary>
    public interface IEmployeeRepository : IGenericRepository<Employee>
    {
        /// <summary>
        /// Kiểm tra xem email của nhân viên có hợp lệ không
        /// </summary>
        /// <param name="email">Email cần kiểm tra</param>
        /// <param name="id">
        /// Nếu id = 0: Kiểm tra email của nhân viên mới
        /// Nếu id <> 0: Kiểm tra email của nhân viên có mã là id
        /// </param>
        /// <returns></returns>
        Task<bool> ValidateEmailAsync(string email, int id = 0);
        Task<bool> ChangePasswordAsync(int employeeID, string newPassword);
        Task<List<Role>> GetAllRolesAsync();
        Task<List<string>> GetRolesOfEmployeeAsync(int employeeID);
        Task<bool> UpdateRolesAsync(int employeeID, List<string> roles);
        Task<UserAccount?> AuthorizeAsync(string username, string password);
    }
}
