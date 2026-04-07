using SV22T1020696.DataLayers.Interfaces;
using SV22T1020696.Models.DataDictionary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SV22T1020696.DataLayers.SQLServer;

namespace SV22T1020696.BusinessLayers
{
    /// <summary>
    /// Cung cấp chức năng xử lý dữ liệu liên quan đến từ điển dữ liệu của ứng dụng
    /// </summary>
    public static class DictionaryDataService
    {
        private static readonly IDataDictionaryRepository<Province> provinceDB;
        static DictionaryDataService()
        {
            provinceDB = new ProvinceRepository(Configuration.ConnectionString);

        }
        /// <summary>
        /// Lấy danh sách các tỉnh thành phố
        /// </summary>
        /// <returns></returns>

        public static async Task<List<Province>> ListProvincesAsync()
        {
            return await provinceDB.ListAsync();
        }
    }
}
