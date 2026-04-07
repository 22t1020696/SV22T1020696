using Microsoft.AspNetCore.Mvc;
using SV22T1020696.BusinessLayers;
using SV22T1020696.Models.Common;
using SV22T1020696.Models.Partner;
namespace SV22T1020696.Admin.Controllers
{
    public class SupplierController : Controller
    {
        
        /// <summary>
        /// Tên biến dùng để lưu điều kiện tìm kiếm nhà cung cấp
        /// </summary>
        private const string SUPPLIER_SEARCH = "SupplierSearchInput";

        /// <summary>
        /// cung cấp chức năng quản lý dữ liệu nhà cung cấp
        /// </summary>
        /// <returns></returns>

        public async Task<IActionResult> Index()
        {
            var input = ApplicationContext.GetSessionData<PaginationSearchInput>(SUPPLIER_SEARCH);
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
        /// Thực hiện tìm kiếm
        /// </summary>
        public async Task<IActionResult> Search(PaginationSearchInput input)
        {
            await Task.Delay(200); //TODO: Nhớ bỏ lệnh này
            var result = await PartnerDataService.ListSuppliersAsync(input);
            ApplicationContext.SetSessionData(SUPPLIER_SEARCH, input);
            return View(result);
        }
        private async Task LoadProvinces()
        {
            ViewBag.Provinces = await DictionaryDataService.ListProvincesAsync();
        }
        public async Task<IActionResult> Create()
        {
            ViewBag.Title = "Bổ sung nhà cung cấp";
            await LoadProvinces();
            return View("Edit", new SV22T1020696.Models.Partner.Supplier());
        }
        [HttpPost]
        public async Task<IActionResult> Create(SV22T1020696.Models.Partner.Supplier model)
        {
            if (string.IsNullOrWhiteSpace(model.SupplierName))
            {
                ModelState.AddModelError("SupplierName", "Tên nhà cung cấp không được để trống");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Title = "Bổ sung nhà cung cấp";
                return View("Edit", model);
            }

            await PartnerDataService.AddSupplierAsync(model);
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Title = "Cập nhật nhà cung cấp";

            var supplier = await PartnerDataService.GetSupplierAsync(id);
            if (supplier == null)
                return RedirectToAction("Index");

             await LoadProvinces();
            return View(supplier);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(SV22T1020696.Models.Partner.Supplier model)
        {
            if (string.IsNullOrWhiteSpace(model.SupplierName))
            {
                ModelState.AddModelError("SupplierName", "Tên nhà cung cấp không được để trống");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Title = "Cập nhật nhà cung cấp";
                return View(model);
            }

            await PartnerDataService.UpdateSupplierAsync(model);
            return RedirectToAction("Index");
        }
        /// <summary>
        /// xóa 1 nhà cung cấp
        /// </summary>
        /// <param name="id">Mã nhà cung cấp cần cập nhật thông tin </param>
        /// <returns></returns>
        // DELETE GET
        public async Task<IActionResult> Delete(int id)
        {
            ViewBag.Title = "Xóa nhà cung cấp";

            var supplier = await PartnerDataService.GetSupplierAsync(id);
            if (supplier == null)
                return RedirectToAction("Index");

            return View(supplier);
        }

        // DELETE POST
        [HttpPost]
        public async Task<IActionResult> Delete(Supplier model)
        {
            await PartnerDataService.DeleteSupplierAsync(model.SupplierID);
            return RedirectToAction("Index");
        }

    }
}
