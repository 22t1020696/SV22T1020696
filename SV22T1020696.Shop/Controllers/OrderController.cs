using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SV22T1020696.BusinessLayers;
using SV22T1020696.Models.Sales;
using SV22T1020696.Shop.AppCodes;
using SV22T1020696.Shop.Services;

namespace SV22T1020696.Shop.Controllers
{
    public class OrderController : Controller
    {
        private readonly ShopSaleDataService _shopSaleDataService;
        private readonly IConfiguration _configuration;
        public OrderController(IConfiguration configuration)
        {
            _configuration = configuration;
            _shopSaleDataService = new ShopSaleDataService(configuration);
        }
        // =========================
        // Trang checkout
        // =========================
        public async Task<IActionResult> Checkout()
        {
            var cart = ShoppingCartService.GetShoppingCart(HttpContext);

            ViewBag.Provinces = await DictionaryDataService.ListProvincesAsync();

            return View(cart);
        }

        // =========================
        // Đặt hàng
        // =========================
        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> Create(string CustomerName, string CustomerPhone, string DeliveryAddress, string DeliveryProvince)
        {
            try
            {
                // ===== Lấy giỏ hàng =====
                var cart = ShoppingCartService.GetShoppingCart(HttpContext);

                // ===== Validate =====
                if (cart == null || cart.Count == 0)
                {
                    return Json(new ApiResult(0, "Giỏ hàng trống"));
                }

                if (string.IsNullOrWhiteSpace(DeliveryAddress))
                    return Json(new ApiResult(0, "Chưa nhập địa chỉ"));

                if (string.IsNullOrWhiteSpace(DeliveryProvince))
                    return Json(new ApiResult(0, "Chưa chọn tỉnh"));

                if (string.IsNullOrWhiteSpace(CustomerName))
                    return Json(new ApiResult(0, "Chưa nhập tên"));

                if (string.IsNullOrWhiteSpace(CustomerPhone))
                    return Json(new ApiResult(0, "Chưa nhập SĐT"));

                // ===== Tạo đơn hàng =====
                int? customerID = HttpContext.Session.GetInt32("CustomerID");

                var order = new Order()
                {
                    CustomerID = customerID, // ✅ gán user
                    DeliveryAddress = DeliveryAddress,
                    DeliveryProvince = DeliveryProvince,
                    OrderTime = DateTime.Now,
                    Status = (OrderStatusEnum)1
                };

                int orderID = await _shopSaleDataService.AddOrderAsync(order);
                if (orderID <= 0)
                {
                    return Json(new ApiResult(0, "Không tạo được đơn hàng"));
                }

                // ===== Lưu chi tiết =====
                foreach (var item in cart)
                {
                    var detail = new OrderDetailViewInfo()
                    {
                        OrderID = orderID,
                        ProductID = item.ProductID,
                        Quantity = item.Quantity,
                        SalePrice = item.SalePrice
                    };

                    await _shopSaleDataService.AddDetailAsync(detail);
                }

                // ===== Xóa giỏ =====
                ShoppingCartService.ClearCart(HttpContext);

                return Json(new { code = orderID, message = "Đặt hàng thành công" });
            }
            catch (Exception ex)
            {
                return Json(new { code = 0, message = ex.Message });
            }
        }

        // =========================
        // Trang lịch sử
        // =========================
        public async Task<IActionResult> History()
        {
            int? customerID = HttpContext.Session.GetInt32("CustomerID");

            if (customerID == null)
                return RedirectToAction("Login", "ShopAccount");

            var data = await _shopSaleDataService.ListOrdersByCustomerAsync(customerID.Value);
            return View(data);


            return View(data);
        }
        public async Task<IActionResult> Details(int orderID)
        {
            int? customerID = HttpContext.Session.GetInt32("CustomerID");
            if (customerID == null)
                return RedirectToAction("Login", "Account");

            var order = await _shopSaleDataService.GetOrderAsync(orderID);
            if (order == null || order.CustomerID != customerID)
                return RedirectToAction("History");

            var details = await _shopSaleDataService.ListDetailsAsync(orderID);

            ViewBag.Order = order;
            return View(details);
        }
    }
}