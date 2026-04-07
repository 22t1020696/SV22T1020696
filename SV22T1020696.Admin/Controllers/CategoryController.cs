using Microsoft.AspNetCore.Mvc;
using SV22T1020696.BusinessLayers;
using SV22T1020696.Models.Common;
using SV22T1020696.Models.Catalog;

namespace SV22T1020696.Admin.Controllers
{
    public class CategoryController : Controller
    {
        /// <summary>
        /// Biến lưu điều kiện tìm kiếm loại hàng
        /// </summary>
        private const string CATEGORY_SEARCH = "CategorySearchInput";
        /// <summary>
        /// Các chức năng quản lý dữ liệu liên quan đến loại hàng
        /// Tìm kiếm và hiển thị danh sách loại hàng
        /// Bổ sung loại hàng mới
        /// Cập nhật thông tin 1 loại hàng
        /// Xóa 1 loại hàng 
        /// </summary>
        /// <param name="id">Nhập mã hàng cần chỉnh sửa</param>
        /// <returns></returns>
        public async Task<IActionResult> Index()
        {
            var input =  ApplicationContext.GetSessionData<PaginationSearchInput>(CATEGORY_SEARCH);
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
        /// Thực hiện tìm kiếm loại hàng
        /// </summary>
        public async Task<IActionResult> Search(PaginationSearchInput input)
        {
            await Task.Delay(200); //TODO: Nhớ bỏ lệnh này
            var result = await CatalogDataService.ListCategoriesAsync(input);
            ApplicationContext.SetSessionData(CATEGORY_SEARCH, input);
            return View(result);
        }

        public IActionResult Create()
        {
            return View("Edit", new Category());
        }
        [HttpPost]
        public async Task<IActionResult> Create(Category model)
        {
            if (string.IsNullOrWhiteSpace(model.CategoryName))
            {
                ModelState.AddModelError("CategoryName", "Tên loại hàng không được để trống");
            }

            if (!ModelState.IsValid)
            {
                return View("Edit", model);
            }

            await CatalogDataService.AddCategoryAsync(model);
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Edit(int id)
        {
            var data = await CatalogDataService.GetCategoryAsync(id);
            if (data == null)
                return RedirectToAction("Index");

            return View(data);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(Category model)
        {
            if (string.IsNullOrWhiteSpace(model.CategoryName))
            {
                ModelState.AddModelError("CategoryName", "Tên loại hàng không được để trống");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            await CatalogDataService.UpdateCategoryAsync(model);
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Delete(int id)
        {
            var data = await CatalogDataService.GetCategoryAsync(id);
            if (data == null)
                return RedirectToAction("Index");

            return View(data);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(Category model)
        {
            await CatalogDataService.DeleteCategoryAsync(model.CategoryID);
            return RedirectToAction("Index");
        }
    }
}
