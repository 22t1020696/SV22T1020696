using System.Security.Cryptography;
using System.Text;

namespace SV22T1020696.Admin.AppCodes
{
    /// <summary>
    /// Lớp cung cấp các hàm tiện ích sử dụng cho mã hóa
    /// </summary>
    public static class CryptHelper
    {
        /// <summary>
        /// Mã hóa MD5 một chuỗi
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static string HashMD5(string input)
        {
            using var md5 = System.Security.Cryptography.MD5.Create();
            var bytes = Encoding.UTF8.GetBytes(input);
            var hash = md5.ComputeHash(bytes);
            return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
        }
    }
}