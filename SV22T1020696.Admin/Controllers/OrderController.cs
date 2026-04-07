using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020696.Admin;
using SV22T1020696.Admin.AppCodes;
using SV22T1020696.BusinessLayers;
using SV22T1020696.Models.Catalog;
using SV22T1020696.Models.Common;
using SV22T1020696.Models.Partner;
using SV22T1020696.Models.Sales;
using System.Reflection.Metadata.Ecma335;
using System.Threading.Tasks;

namespace SV22T1020696.Admin.Controllers
{
    /// <summary>
    /// Cung cấp các chức năng liên quan đến nghiệp vụ bán hàng
    /// </summary>
    /// <returns></returns>
    ///[Authorize(Roles = $"{WebUserRoles.Sales},{WebUserRoles.Administrator}")]
   // [Authorize(Policy = "ManageOrder")]
    public class OrderController : Controller
    {
        #region Tìm kiếm đơn hàng
        private const string ORDER_SEARCH = "OrderSearchInput";
        /// <summary>
        /// Giao diện để nhập đầu vào tìm kiếm đơn hàng và hiển thị kết quả tìm kiếm
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> Index()
        {
            var input = ApplicationContext.GetSessionData<OrderSearchInput>(ORDER_SEARCH);
            if (input == null)
            {
                input = new OrderSearchInput()
                {
                    Page = 1,
                    PageSize = ApplicationContext.PageSize,
                    SearchValue = "",
                    Status = 0,
                    DateFrom = null,
                    DateTo = null
                };
            }
            return View(input);
        }

        public async Task<IActionResult> Search(OrderSearchInput input)
        {
            var result = await SalesDataService.ListOrdersWithTotalAsync(input);
            ApplicationContext.SetSessionData(ORDER_SEARCH, input);

            // Sửa View(result) thành PartialView(result) để chỉ render bảng dữ liệu 
            // không render lại toàn bộ khung trang (Header/Footer)
            return PartialView(result);
        }
        #endregion

        #region Tạo đơn hàng
        private const string PRODUCT_SEARCH = "SearchProductToSale";
        /// <summary>
        /// Giao diện cung cấp các chức năng tác nghiệp liên quan đến việc lập đơn hàng mới
        /// </summary>
        /// <returns></returns>

        [HttpGet]

        public IActionResult Create()
        {
            var input = ApplicationContext.GetSessionData<ProductSearchInput>(PRODUCT_SEARCH);
            if (input == null)
                input = new ProductSearchInput()
                {
                    Page = 1,
                    PageSize = 3
                };
            return View(input);
        }

        public async Task<IActionResult> SearchProduct(ProductSearchInput input)
        {
            var result = await CatalogDataService.ListProductsAsync(input);
            ApplicationContext.SetSessionData(PRODUCT_SEARCH, input);
            return View(result);
        }
        public IActionResult ShowCart()
        {
            var cart = ShoppingCartService.GetShoppingCart();
            return PartialView("_Cart", cart);
        }
        /// <summary>
        /// Thêm vào giỏ hàng
        /// </summary>
        /// <param name="productID"></param>
        /// <param name="quantity"></param>
        /// <param name="salePrice"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> AddCartItem(int productID, int quantity, decimal salePrice)
        {
            if (quantity <= 0)
                return Json(new ApiResult(0, "Số lượng không hợp lệ"));
            if (salePrice < 0)
                return Json(new ApiResult(0, "Giá bán không hợp lệ"));

            var product = await CatalogDataService.GetProductAsync(productID);
            if (product == null)
                return Json(new ApiResult(0, "Mặt hàng không tồn tại"));
            if (!product.IsSelling)
                return Json(new ApiResult(0, "Mặt hàng đã ngừng bán bán"));

            var item = new OrderDetailViewInfo()
            {
                ProductID = productID,
                ProductName = product.ProductName,
                Quantity = quantity,
                SalePrice = salePrice,
                Unit = product.Unit,
                Photo = product.Photo ?? "nophoto.png"
            };
            ShoppingCartService.AddItemToCart(item);

            return Json(new ApiResult(1));
        }

        [HttpPost]
        public IActionResult CreatePost()
        {
            // TODO: Lưu DB

            return RedirectToAction("Index"); // hoặc RedirectToAction("Index")
        }


        #endregion

        #region Xem và xử lý đơn hàng
        /// <summary>
        /// Hiển thị thông tin chi tiết của 1 đơn hàng và các chức năng xử lý trên đơn hàng
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> Detail(int id)
        {
            // 1. Lấy thông tin đơn hàng
            var order = await SalesDataService.GetOrderViewInfoAsync(id);
            if (order == null)
                return RedirectToAction("Index"); // Nếu không có đơn hàng, quay về Index

            // 2. Lấy danh sách chi tiết đơn hàng
            var details = await SalesDataService.ListDetailsAsync(id);

            // 3. Gói vào ViewModel
            var vm = new OrderDetailPageViewModel
            {
                Order = order,
                Details = details
            };

            // 4. Trả về view với model duy nhất
            return View(vm);
        }
        /// <summary>
        /// Cập nhật thông tin về giá và số lượng giá bán của 1 mặt hàng của giỏ hàng 
        /// </summary>
        /// <param name="productID">Mã mặt hàng cần thay đổi số lượng mặt giá</param>
        /// <returns></returns>
        public IActionResult EditCartItem(int productID)
        {
            var cart = ShoppingCartService.GetShoppingCart();
            var item = cart.FirstOrDefault(x => x.ProductID == productID);

            if (item == null)
                return Content("Không tìm thấy sản phẩm");

            // 🔥 Map sang OrderDetailViewInfo
            var model = new OrderDetailViewInfo
            {
                ProductID = item.ProductID,
                ProductName = item.ProductName,
                Quantity = item.Quantity,
                SalePrice = item.SalePrice,
                Photo = item.Photo
            };

            return PartialView("UpdateCartItem", model);
        }
        /// <summary>
        /// Cập nhật mặt hàng trong
        /// </summary>
        /// <param name="productId"></param>
        /// <param name="quantity"></param>
        /// <param name="salePrice"></param>
        /// <returns></returns>
        [HttpPost]
        public IActionResult UpdateCartItem(int productID, int quantity, decimal salePrice)
        {
            if (productID <= 0)
                return Json(new ApiResult(0, "Sản phẩm không hợp lệ"));

            if (quantity <= 0)
                return Json(new ApiResult(0, "Số lượng phải > 0"));

            if (salePrice <= 0)
                return Json(new ApiResult(0, "Giá không hợp lệ"));

            // Gọi service (đã tự lưu session bên trong)
            ShoppingCartService.UpdateCartItem(productID, quantity, salePrice);

            return Json(new ApiResult(1, "Cập nhật thành công"));
        }

        //SIngle Responsibility:chức năng đơn lẻ tránh gộp đa năng solid
        //KISS trong phát triển phần mềm là gì
        /// <summary>
        /// Xóa 1 mặt hàng ra khỏi giỏ hàng 
        /// </summary>
        /// <param name="productID">Mã mặt hàng cần xóa khỏi giỏ hàng</param>
        /// <returns></returns>
        public IActionResult DeleteCartItem(int productID = 0)
        {
            if (Request.Method == "POST")
            {
                ShoppingCartService.RemoveCartItem(productID);
                return Json(new ApiResult(1));
            }
            var item = ShoppingCartService.GetCartItem(productID);
            return PartialView(item);
        }
        /// <summary>
        /// Xóa trông giỏ hàng
        /// </summary>
        /// <returns></returns>
        public IActionResult ClearCart()
        {
            if (Request.Method == "POST")
            {
                ShoppingCartService.ClearCart();
                return Json(new ApiResult(1));
            }

            return PartialView();
        }
        /// <summary>
        /// Tạo đơn hàng mới/lập đơn hàng
        /// </summary>
        /// <param name="customerID"></param>
        /// <param name="province"></param>
        /// <param name="address"></param>
        /// <returns></returns>

        [HttpPost]
        public async Task<IActionResult> CreateOrder(int customerID = 0, string province = "", string address = "", int shipperID = 0)
        {
            // 1. Kiểm tra dữ liệu đầu vào
            if (string.IsNullOrWhiteSpace(province) || string.IsNullOrWhiteSpace(address))
            {
                return Json(new ApiResult(0, "Vui lòng cung cấp đầy đủ tỉnh thành và địa chỉ giao hàng"));
            }

            // Sửa lỗi: Sử dụng đúng tên biến shipperID (chữ s viết thường)
            if (shipperID <= 0)
            {
                return Json(new ApiResult(0, "Vui lòng chọn người giao hàng"));
            }

            var cart = ShoppingCartService.GetShoppingCart();
            if (cart == null || cart.Count == 0)
            {
                return Json(new ApiResult(0, "Giỏ hàng đang trống"));
            }

            // 2. Khởi tạo đối tượng đơn hàng
            var order = new Order()
            {
                CustomerID = (customerID <= 0) ? null : (int?)customerID,
                DeliveryProvince = province,
                DeliveryAddress = address,
                ShipperID = (shipperID <= 0) ? null : (int?)shipperID, // Đã mở comment và dùng đúng biến
                OrderTime = DateTime.Now,
                Status = OrderStatusEnum.New
            };

            // 3. Lưu đơn hàng vào Database
            int orderID = await SalesDataService.AddOrderAsync(order);

            // 4. Lưu chi tiết đơn hàng
            foreach (var item in cart)
            {
                var detail = new OrderDetail()
                {
                    OrderID = orderID,
                    ProductID = item.ProductID,
                    Quantity = item.Quantity,
                    SalePrice = item.SalePrice
                };

                await SalesDataService.AddDetailAsync(detail);
            }

            // Xóa giỏ hàng sau khi lập đơn hàng thành công (nếu cần)
            // ShoppingCartService.ClearCart(); 

            return Json(new ApiResult(orderID));
        }
        /// <summary>
        /// Duyệt, chấp nhận đơn hàng
        /// </summary>
        /// <param name="id">Mã của đơn hàng cần duyệt</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> Accept(int id)
        {
            // Sử dụng Service để lấy đầy đủ thông tin ViewInfo (bao gồm CustomerName, TotalAmount...)
            var order = await SalesDataService.GetOrderViewInfoAsync(id);
            if (order == null)
                return NotFound();

            // Kiểm tra nếu đơn hàng không ở trạng thái "Vừa tạo" thì không cho duyệt
            if (order.Status != OrderStatusEnum.New)
            {
                return Content("Đơn hàng không ở trạng thái hợp lệ để duyệt.");
            }

            return PartialView(order);
        }

        [HttpPost]
        public async Task<IActionResult> Accept(int id, string _ = "")
        {
            var userData = User.GetUserData();
            if (userData == null) return Challenge(); // Trả về 401 nếu chưa login

            int employeeID = int.Parse(userData.UserId);

            // Thực hiện duyệt
            bool result = await SalesDataService.AcceptOrderAsync(id, employeeID);

            if (!result)
            {
                // Nếu lỗi, có thể trả về một nội dung thông báo ngay trong Modal
                return Content("Không thể duyệt đơn hàng. Vui lòng kiểm tra lại trạng thái hoặc quyền hạn.");
            }

            // Nếu thành công, điều hướng về trang chi tiết
            return RedirectToAction("Detail", new { id = id });
        }
        /// <summary>
        /// Chuyển đơn hàng cho người giao hàng
        /// </summary>
        /// <param name="id">MÃ đơn hàng cần xử lý</param>
        /// <returns></returns>
        public async Task<IActionResult> Shipping(int id)
        {
            var order = await SalesDataService.GetOrderViewInfoAsync(id);
            if (order == null)
                return NotFound();

            return PartialView(order);
        }
        [HttpPost]
        public async Task<IActionResult> ShippingPost(int id, int shipperId)
        {
            if (shipperId <= 0)
            {
                TempData["ErrorMessage"] = "Vui lòng chọn người giao hàng.";
                return RedirectToAction("Detail", new { id = id });
            }

            bool result = await SalesDataService.ShipOrderAsync(id, shipperId);

            if (result)
                TempData["Message"] = "Đơn hàng đã được giao cho Shipper.";
            else
                TempData["ErrorMessage"] = "Không thể chuyển giao đơn hàng.";

            return RedirectToAction("Detail", new { id = id });
        }
        /// <summary>
        /// Ghi nhận kết thúc thành công đơn hàng
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> Finish(int id)
        {
            var order = await SalesDataService.GetOrderViewInfoAsync(id);
            if (order == null)
                return NotFound();

            return PartialView(order);
        }
        [HttpPost]
        public async Task<IActionResult> FinishPost(int id)
        {
            bool result = await SalesDataService.CompleteOrderAsync(id);

            if (result)
            {
                TempData["Message"] = "Đơn hàng đã được hoàn tất thành công.";
            }
            else
            {
                TempData["ErrorMessage"] = "Không thể hoàn tất đơn hàng. Vui lòng kiểm tra lại trạng thái.";
            }

            // Quay lại trang chi tiết đơn hàng thay vì trả về chuỗi JSON thô
            return RedirectToAction("Detail", new { id = id });
        }
        /// <summary>
        /// Hiển thị modal xác nhận từ chối đơn hàng (GET)
        /// </summary>
        public async Task<IActionResult> Reject(int id)
        {
            var order = await SalesDataService.GetOrderViewInfoAsync(id);
            if (order == null)
                return NotFound();

            // Lấy thông tin người dùng đang đăng nhập để hiển thị lên Modal
            var userData = User.GetUserData();
            if (userData != null)
            {
                ViewBag.EmployeeID = userData.UserId;
                ViewBag.EmployeeName = userData.DisplayName;
            }
            else
            {
                ViewBag.EmployeeID = "0";
                ViewBag.EmployeeName = "Chưa xác định";
            }

            return PartialView(order);
        }

        /// <summary>
        /// Xử lý thực hiện từ chối đơn hàng (POST)
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> RejectPost(int id, int employeeId)
        {
            // Thực hiện gọi Business Layer để xử lý từ chối
            // Theo code SalesDataService: RejectOrderAsync(int orderID, int employeeID)
            bool result = await SalesDataService.RejectOrderAsync(id, employeeId);

            if (result)
            {
                TempData["Message"] = $"Đơn hàng #{id} đã bị từ chối.";
                return RedirectToAction("Detail", new { id = id });
            }
            else
            {
                // Nếu thất bại, quay lại trang chi tiết và thông báo lỗi
                TempData["ErrorMessage"] = "Không thể từ chối đơn hàng (Trạng thái đơn hàng không hợp lệ).";
                return RedirectToAction("Detail", new { id = id });
            }
        }
        /// <summary>
        /// Hủy đơn hàng
        /// </summary>
        /// <param name="id">Mã đơn hàng caand xử lý</param>
        /// <returns></returns>
        public async Task<IActionResult> Cancel(int id)
        {
            var order = await SalesDataService.GetOrderViewInfoAsync(id);
            if (order == null)
                return NotFound();

            // Lấy thông tin nhân viên để hiển thị lên Modal
            var userData = User.GetUserData();
            ViewBag.EmployeeID = userData?.UserId ?? "0";
            ViewBag.EmployeeName = userData?.DisplayName ?? "N/A";

            return PartialView(order);
        }

        [HttpPost]
        public async Task<IActionResult> CancelPost(int id)
        {
            // Lấy ID nhân viên trực tiếp từ phiên đăng nhập để đảm bảo tính an toàn
            var userData = User.GetUserData();
            int employeeId = int.Parse(userData?.UserId ?? "0");

            if (employeeId == 0)
            {
                TempData["ErrorMessage"] = "Phiên đăng nhập hết hạn. Vui lòng đăng nhập lại.";
                return RedirectToAction("Detail", new { id = id });
            }

            bool result = await SalesDataService.CancelOrderAsync(id, employeeId);

            if (result)
                TempData["Message"] = $"Đơn hàng #{id} đã được hủy thành công.";
            else
                TempData["ErrorMessage"] = "Không thể hủy đơn hàng này (Trạng thái không hợp lệ).";

            return RedirectToAction("Detail", new { id = id });
        }
        /// <summary>
        /// Hiển thị giao diện xác nhận xóa
        /// </summary>
        public async Task<IActionResult> Delete(int id)
        {
            var order = await SalesDataService.GetOrderViewInfoAsync(id);
            if (order == null)
                return NotFound();

            return PartialView(order);
        }

        /// <summary>
        /// Thực hiện xóa đơn hàng
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> DeletePost(int id)
        {
            bool result = await SalesDataService.DeleteOrderAsync(id);
            if (result)
            {
                TempData["Message"] = "Đơn hàng đã được xóa thành công.";
                return RedirectToAction("Index"); // Quay lại danh sách đơn hàng
            }
            else
            {
                TempData["ErrorMessage"] = "Không thể xóa đơn hàng này (có thể đơn hàng đã có dữ liệu liên quan).";
                return RedirectToAction("Detail", new { id = id });
            }
        }
        #endregion
    }
}