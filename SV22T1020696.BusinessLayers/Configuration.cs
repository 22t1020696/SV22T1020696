using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SV22T1020696.BusinessLayers
{
    public static class Configuration
    {
        private static string _connectionString = " ";
        /// <summary>
        /// Khởi tạo cấu hình cho Busniess Layer
        /// hàm này phải gọi trước khi chạy ứng dụng
        /// </summary>
        /// <param name="connectionString">Chuỗi kết nối đến CSDL</param>"
        public static void Initialize(string connectionString)
        {
            _connectionString = connectionString ?? "";
        }
        /// <summary>
        /// Lấy chuỗi kết nối đến CSDL
        /// </summary>
      
        public static string ConnectionString => _connectionString;
    }
}
