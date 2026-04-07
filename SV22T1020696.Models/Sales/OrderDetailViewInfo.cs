using System;

namespace SV22T1020696.Models.Sales
{
    public class OrderDetailViewInfo
    {
        public int OrderID { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; } = "";
        public string Unit { get; set; } = "";
        public string Photo { get; set; } = "nophoto.png";
        public int Quantity { get; set; }
        public decimal SalePrice { get; set; }

        // Giá đơn vị (để view dùng)
        public decimal Price => SalePrice;

        // Thành tiền
        public decimal Amount => Quantity * SalePrice;
        public decimal TotalPrice => Amount;
    }
}