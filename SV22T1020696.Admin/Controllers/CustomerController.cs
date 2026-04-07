using Microsoft.AspNetCore.Mvc;
using SV22T1020696.BusinessLayers;
using SV22T1020696.Models.Common;
using SV22T1020696.Models.Partner;
using System.Threading.Tasks;

namespace SV22T1020696.Admin.Controllers
{
    public class CustomerController : Controller
    {
        private const string CUSTOMER_SEARCH = "CustomerSearchInput";

        public IActionResult Index()
        {
            var input = ApplicationContext.GetSessionData<PaginationSearchInput>(CUSTOMER_SEARCH);
            if (input == null)
            {
                input = new PaginationSearchInput()
                {
                    Page = 1,
                    PageSize = ApplicationContext.PageSize,
                    SearchValue = ""
                };
            }
            return View(input);
        }

        public async Task<IActionResult> Search(PaginationSearchInput input)
        {
            var result = await PartnerDataService.ListCustomersAsync(input);
            ApplicationContext.SetSessionData(CUSTOMER_SEARCH, input);
            return View(result);
        }

        // CREATE
        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung khách hàng";
            return View("Edit", new Customer() { CustomerID = 0 });
        }

        // EDIT
        public async Task<IActionResult> Edit(int id)
        {
            var model = await PartnerDataService.GetCustomerAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            ViewBag.Title = "Cập nhật khách hàng";
            return View("Edit", model);
        }

        // SAVE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveData(Customer data)
        {
            try
            {
                ViewBag.Title = data.CustomerID == 0
                    ? "Bổ sung khách hàng"
                    : "Cập nhật khách hàng";

                // ===== VALIDATE =====
                if (string.IsNullOrWhiteSpace(data.CustomerName))
                    ModelState.AddModelError(nameof(data.CustomerName), "Tên khách hàng không được để trống");

                if (string.IsNullOrWhiteSpace(data.Email))
                    ModelState.AddModelError(nameof(data.Email), "Email không được để trống");
                else if (!await PartnerDataService.ValidatelCustomerEmailAsync(data.Email, data.CustomerID))
                    ModelState.AddModelError(nameof(data.Email), "Email đã tồn tại");

                if (string.IsNullOrWhiteSpace(data.Province))
                    ModelState.AddModelError(nameof(data.Province), "Chưa chọn tỉnh/thành");

                // ❗ QUAN TRỌNG: nếu lỗi thì quay lại form
                if (!ModelState.IsValid)
                {
                    return View("Edit", data);
                }

                // ===== CHUẨN HÓA =====
                data.ContactName ??= data.CustomerName;
                data.Phone ??= "";
                data.Address ??= "";
                data.Province ??= "";

                // ===== SAVE =====
                if (data.CustomerID == 0)
                {
                    await PartnerDataService.AddCustomerAsync(data);
                }
                else
                {
                    await PartnerDataService.UpdateCustomerAsync(data);
                }

                // ===== THÀNH CÔNG =====
                TempData["Success"] = "Lưu khách hàng thành công!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                // Debug lỗi thật
                ModelState.AddModelError("Error", ex.Message);
                return View("Edit", data);
            }
        }
        // DELETE (GET: hiển thị xác nhận)
        public async Task<IActionResult> Delete(int id)
        {
            var model = await PartnerDataService.GetCustomerAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            ViewBag.Title = "Xóa khách hàng";
            return View(model);
        }

        // DELETE (POST: thực hiện xóa)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Customer data)
        {
            if (await PartnerDataService.IsUsedCustomerAsync(data.CustomerID))
            {
                ModelState.AddModelError("Error", "Khách hàng đang có dữ liệu liên quan, không thể xóa");
                return View(data);
            }

            bool result = await PartnerDataService.DeleteCustomerAsync(data.CustomerID);

            if (!result)
            {
                ModelState.AddModelError("Error", "Xóa khách hàng thất bại");
                return View(data);
            }

            return RedirectToAction("Index");
        }
        // =======================
        // CHANGE PASSWORD (GET)
        // =======================
        public async Task<IActionResult> ChangePassword(int id)
        {
            var model = await PartnerDataService.GetCustomerAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            ViewBag.Title = "Đổi mật khẩu khách hàng";
            return View(model);
        }

        // =======================
        // CHANGE PASSWORD (POST)
        // =======================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(int customerID, string newPassword, string confirmPassword)
        {
            var customer = await PartnerDataService.GetCustomerAsync(customerID);
            if (customer == null)
                return RedirectToAction("Index");

            ViewBag.Title = "Đổi mật khẩu khách hàng";

            // ===== VALIDATE =====
            if (string.IsNullOrWhiteSpace(newPassword))
                ModelState.AddModelError("newPassword", "Mật khẩu mới không được để trống");

            if (newPassword != confirmPassword)
                ModelState.AddModelError("confirmPassword", "Xác nhận mật khẩu không đúng");

            if (!ModelState.IsValid)
                return View(customer);

            // ===== SAVE =====
            bool result = await PartnerDataService.ChangeCustomerPasswordAsync(customerID, newPassword);

            if (!result)
            {
                ModelState.AddModelError("Error", "Đổi mật khẩu thất bại");
                return View(customer);
            }

            TempData["Success"] = "Đổi mật khẩu thành công!";
            return RedirectToAction("Index");
        }
    }
}