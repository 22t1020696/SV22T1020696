using Microsoft.AspNetCore.Mvc;
using SV22T1020696.BusinessLayers;
using SV22T1020696.Models.Common;
using SV22T1020696.Models.Partner;

namespace SV22T1020696.Admin.Controllers
{
    /// <summary>
    /// Quản lý dữ liệu liên quan đến người giao hàng
    /// </summary>
    public class ShipperController : Controller
    {
     
        ///<summary>
        /// Tên biến lưu điều kiện tìm kiếm trong ssession
        ///</summary>
        private const string SHIPPER_SEARCH = "ShipperSearchInput";

        /// <summary>
        /// Tìm kiếm và hiển thị thông tin người giao hàng
        /// </summary>

        public async Task<IActionResult> Index()
        {
            var input = ApplicationContext.GetSessionData<PaginationSearchInput>(SHIPPER_SEARCH);

            if (input == null)
                input = new PaginationSearchInput()
                {
                    Page = 1,
                    PageSize = ApplicationContext.PageSize,
                    SearchValue = ""
                };
            return View(input);
        }
        /// <summary>
        /// Tìm kiếm và trả về kết quả tìm kiếm người giao hàng
        /// </summary>
        public async Task<IActionResult> Search(PaginationSearchInput input)
        {
       
            var result = await PartnerDataService.ListShippersAsync(input);
            ApplicationContext.SetSessionData(SHIPPER_SEARCH, input);
            return View(result);
        }
        // CREATE
        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung người giao hàng";
            return View("Edit", new Shipper() { ShipperID = 0 });
        }

        // EDIT
        public async Task<IActionResult> Edit(int id)
        {
            var model = await PartnerDataService.GetShipperAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            ViewBag.Title = "Cập nhật người giao hàng";
            return View("Edit", model);
        }

        // SAVE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveData(Shipper data)
        {
            ViewBag.Title = data.ShipperID == 0
                ? "Bổ sung người giao hàng"
                : "Cập nhật người giao hàng";

            // VALIDATE
            if (string.IsNullOrWhiteSpace(data.ShipperName))
                ModelState.AddModelError(nameof(data.ShipperName), "Tên người giao hàng không được để trống");

            if (string.IsNullOrWhiteSpace(data.Phone))
                ModelState.AddModelError(nameof(data.Phone), "Điện thoại không được để trống");

            if (!ModelState.IsValid)
                return View("Edit", data);

            // SAVE DB
            if (data.ShipperID == 0)
                await PartnerDataService.AddShipperAsync(data);
            else
                await PartnerDataService.UpdateShipperAsync(data);

            return RedirectToAction("Index");
        }
        // GET: Hiển thị xác nhận xóa
        public async Task<IActionResult> Delete(int id)
        {
            var model = await PartnerDataService.GetShipperAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            ViewBag.Title = "Xóa người giao hàng";
            return View( model);
        }

        // POST: Thực hiện xóa
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Shipper data)
        {
            if (await PartnerDataService.IsUsedShipperAsync(data.ShipperID))
            {
                ModelState.AddModelError("Error", "Người giao hàng đang được sử dụng, không thể xóa");
                return View("Delete", data);
            }

            bool result = await PartnerDataService.DeleteShipperAsync(data.ShipperID);

            if (!result)
            {
                ModelState.AddModelError("Error", "Xóa thất bại");
                return View("Delete", data);
            }

            return RedirectToAction("Index");
        }
    }

}
