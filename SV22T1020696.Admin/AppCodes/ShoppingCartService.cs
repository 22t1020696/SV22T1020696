using SV22T1020696.Admin;
using SV22T1020696.Models.Sales;
using System.Diagnostics.Eventing.Reader;

namespace SV22T1020696.Admin.AppCodes
{
    /// <summary>
    /// Cung cấp các chức năng xử lý trên giỏ hnagf
    /// </summary>
    public static class ShoppingCartService
    {
        /// <summary>
        /// Tên biến dùng để lưu giỏ hàng trong sesion
        /// </summary>
        private const string CART = "ShoppingCart";

        //Lấy giỏ hàng từ session
        public static List<OrderDetailViewInfo> GetShoppingCart()
        {
            var cart = ApplicationContext.GetSessionData<List<OrderDetailViewInfo>>(CART);
            if (cart == null)
            {
                cart = new List<OrderDetailViewInfo>();
                ApplicationContext.SetSessionData(CART, cart);
            }
            return cart;
        }

        //Lấy thông tin 1 mặt hàng trong giỏ hàng

        public static OrderDetailViewInfo? GetCartItem(int productID)
        {
            var cart = GetShoppingCart();
            var item = cart.Find(m => m.ProductID == productID);
            return item;
        }

        //Thêm mặt hàng vào giỏ hàng
        public static void AddItemToCart(OrderDetailViewInfo item)
        {
            var cart = GetShoppingCart();
            var existItem = cart.Find(m => m.ProductID == item.ProductID);
            if (existItem == null)
            {
                cart.Add(item);
            }
            else
            {
                existItem.Quantity += item.Quantity;
                existItem.SalePrice = item.SalePrice;
            }
            ApplicationContext.SetSessionData(CART, cart);
        }

        //Cập nhật số lượng và giá bán của 1 mặt hàng trong giỏ
        public static void UpdateCartItem(int productID, int quantity, decimal salePrice)
        {
            var cart = GetShoppingCart();
            var existItem = cart.Find(m => m.ProductID == productID);
            if (existItem != null)
            {
                existItem.Quantity = quantity;
                existItem.SalePrice = salePrice;
                ApplicationContext.SetSessionData(CART, cart);
            }
        }

        //Xoá 1 mặt hàng ra khỏi giỏ hàng
        public static void RemoveCartItem(int productID)
        {
            var cart = GetShoppingCart();
            int index = cart.FindIndex(m => m.ProductID == productID);
            if (index >= 0)
            {
                cart.RemoveAt(index);
                ApplicationContext.SetSessionData(CART, cart);
            }


        }//Xoá toàn bộ giỏ 
        public static void ClearCart()
        {
            var cart = new List<OrderDetailViewInfo>();
            ApplicationContext.SetSessionData(CART, cart);


        }
    }
}
