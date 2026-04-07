using SV22T1020696.Models.Common;
using System.Collections.Generic;

namespace SV22T1020696.Models.Catalog
{
    // Kế thừa giúp lớp này tự động có Page, PageSize, RowCount, DataItems
    public class ProductSearchResult : PagedResult<Product>
    {
        // Chỉ giữ lại các tiêu chí lọc riêng của mặt hàng
        public int? CategoryID { get; set; }
        public int? SupplierID { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public string SearchValue { get; set; } = "";
    }
}