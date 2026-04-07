using SV22T1020696.Models.Common;

namespace SV22T1020696.Models.Sales
{
    /// <summary>
    /// Đầu vào tìm kiếm, phân trang đơn hàng
    /// </summary>
    public class OrderSearchInput : PaginationSearchInput
    {
        /// <summary>
        /// Trạng thái đơn hàng
        /// </summary>
        public OrderStatusEnum Status { get; set; }
        /// <summary>
        /// Từ ngày (ngày lập đơn hàng)
        /// </summary>
        public DateTime? DateFrom { get; set; }
        /// <summary>
        /// Đến ngày (ngày lập đơn hàng)
        /// </summary>
        public DateTime? DateTo { get; set; }
        /// <summary>
        /// Tìm theo khách hàng
        /// </summary>
        public string? CustomerName { get; set; }

        /// <summary>
        /// Tìm theo số điện thoại
        /// </summary>
        public string? Phone { get; set; }
    }
}
