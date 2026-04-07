namespace SV22T1020696.Models.Cart
{
    public class CartItem
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; } = "";
        public int Quantity { get; set; } = 1;
        public decimal SalePrice { get; set; } = 0;
        public string Unit { get; set; } = "";
        public string Photo { get; set; } = "";
    }
}