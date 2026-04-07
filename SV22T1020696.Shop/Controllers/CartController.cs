using Microsoft.AspNetCore.Mvc;
using SV22T1020696.Models.Cart;
using SV22T1020696.Shop.Services;


namespace SV22T1020696.Shop.Controllers
{
    public class CartController : Controller
    {
        // Hiển thị giỏ hàng
        public IActionResult Index()
        {
            var cart = ShoppingCartService.GetShoppingCart(HttpContext);
            return View(cart);
        }

        // Thêm sản phẩm vào giỏ hàng
        [HttpPost]
        public IActionResult Add(int productID, int quantity, decimal salePrice, string productName, string photo)
        {
            if (quantity <= 0) quantity = 1;

            var item = new CartItem
            {
                ProductID = productID,
                Quantity = quantity,
                SalePrice = salePrice,
                ProductName = productName,
                Photo = photo
            };

            ShoppingCartService.AddItemToCart(HttpContext, item);

            return Json(new { code = 1, message = "Đã thêm vào giỏ hàng" });
        }

        // Xóa sản phẩm khỏi giỏ hàng
        [HttpPost]
        public IActionResult Remove(int productID)
        {
            ShoppingCartService.RemoveCartItem(HttpContext, productID);
            return Json(new { code = 1, message = "Đã xóa sản phẩm" });
        }

        // Xóa sạch giỏ hàng
        [HttpPost]
        public IActionResult Clear()
        {
            ShoppingCartService.ClearCart(HttpContext);
            return Json(new { code = 1, message = "Đã xóa giỏ hàng" });
        }

        // Cập nhật số lượng sản phẩm
        [HttpPost]
        public IActionResult Update(int productID, int quantity, decimal salePrice)
        {
            var item = new CartItem
            {
                ProductID = productID,
                Quantity = quantity,
                SalePrice = salePrice
            };
            ShoppingCartService.UpdateCartItem(HttpContext, productID, quantity, salePrice);
            return Json(new { code = 1, message = "Cập nhật thành công" });
        }
    }
}