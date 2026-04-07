using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020696.Admin.AppCodes;
using SV22T1020696.Admin.Models;
using SV22T1020696.DataLayers.Interfaces;
using SV22T1020696.DataLayers.SQLServer;
using SV22T1020696.Models.Catalog;

namespace SV22T1020696.Admin.Controllers
{
    //[Authorize(Roles = WebUserRoles.Administrator + "," + WebUserRoles.DataManager + "," + WebUserRoles.Product)]
    public class ProductController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository; // Thêm dòng này
        private readonly ISupplierRepository _supplierRepository; // Thêm dòng này

        public ProductController(IProductRepository productRepository,
                                 ICategoryRepository categoryRepository,
                                 ISupplierRepository supplierRepository)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _supplierRepository = supplierRepository;
        }


        // ================== LIST ==================
        public async Task<IActionResult> Index(ProductSearchInput input)
        {
            if (input.PageSize <= 0) input.PageSize = 10;
            if (input.Page <= 0) input.Page = 1;

            // --- LẤY DỮ LIỆU CHO DROPDOWN LIST ---
            // Giả sử hàm ListAsync của bạn trả về PagedResult, hãy lấy .DataItems
            var categories = await _categoryRepository.ListAsync("");
            ViewBag.Categories = categories.DataItems;

            var suppliers = await _supplierRepository.ListAsync("");
            ViewBag.Suppliers = suppliers.DataItems;
            // -------------------------------------

            var result = await _productRepository.ListAsync(input);

            var model = new ProductSearchResult()
            {
                Page = input.Page,
                PageSize = input.PageSize,
                SearchValue = input.SearchValue ?? "",
                CategoryID = input.CategoryID,
                SupplierID = input.SupplierID,
                MinPrice = input.MinPrice,
                MaxPrice = input.MaxPrice,
                RowCount = result.RowCount,
                DataItems = result.DataItems
            };

            return View(model);
        }

        // ================== SEARCH ==================
        public async Task<IActionResult> Search(ProductSearchInput input)
        {
            return await Index(input); // 👉 GỌN: dùng lại Index
        }

        // 
        // ================== CREATE ==================
        [HttpPost]
        public async Task<IActionResult> Create(Product model)
        {
            // FIX CỨNG lỗi NULL
            if (string.IsNullOrWhiteSpace(model.ProductName))
            {
                ModelState.AddModelError("ProductName", "Tên mặt hàng không được để trống");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Title = "Bổ sung sản phẩm";
                ViewBag.Categories = (await _categoryRepository.ListAsync("")).DataItems;
                ViewBag.Suppliers = (await _supplierRepository.ListAsync("")).DataItems;
                ViewBag.Units = await _productRepository.ListUnitsAsync();

                return View("Edit", model);
            }

            await _productRepository.AddAsync(model);
            return RedirectToAction("Index");
        }


        // ================== CREATE (GET) ==================
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Title = "Bổ sung sản phẩm";
            ViewBag.Categories = (await _categoryRepository.ListAsync("")).DataItems;
            ViewBag.Suppliers = (await _supplierRepository.ListAsync("")).DataItems;
            ViewBag.Units = await _productRepository.ListUnitsAsync();

            return View("Edit", new Product());
        }
        // ================== EDIT ==================
        [HttpPost]
        public async Task<IActionResult> Edit(Product model, IFormFile? uploadPhoto)
        {
            // FIX NULL
            if (string.IsNullOrWhiteSpace(model.ProductName))
            {
                ModelState.AddModelError("ProductName", "Tên mặt hàng không được để trống");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Title = model.ProductID == 0 ? "Bổ sung sản phẩm" : "Cập nhật sản phẩm";
                ViewBag.Categories = (await _categoryRepository.ListAsync("")).DataItems;
                ViewBag.Suppliers = (await _supplierRepository.ListAsync("")).DataItems;
                ViewBag.Units = await _productRepository.ListUnitsAsync();

                return View(model);
            }

            // Upload ảnh
            if (uploadPhoto != null)
            {
                string fileName = $"{DateTime.Now.Ticks}_{uploadPhoto.FileName}";
                string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/products", fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await uploadPhoto.CopyToAsync(stream);
                }

                model.Photo = fileName;
            }

            if (model.ProductID == 0)
                await _productRepository.AddAsync(model);
            else
                await _productRepository.UpdateAsync(model);

            return RedirectToAction("Index");
        }

        // ================== EDIT (GET) ==================
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var data = await _productRepository.GetAsync(id);
            if (data == null)
                return RedirectToAction("Index");

            ViewBag.Title = "Cập nhật sản phẩm";
            ViewBag.Categories = (await _categoryRepository.ListAsync("")).DataItems;
            ViewBag.Suppliers = (await _supplierRepository.ListAsync("")).DataItems;
            ViewBag.Units = await _productRepository.ListUnitsAsync();

            return View(data);
        }

        // ================== ATTRIBUTE (POST) ==================
        [HttpPost]
        public async Task<IActionResult> SaveAttribute(ProductAttribute data)
        {
            if (string.IsNullOrEmpty(data.AttributeName) || string.IsNullOrEmpty(data.AttributeValue))
                return View("EditAttribute", data);

            if (data.AttributeID == 0)
                await _productRepository.AddAttributeAsync(data);
            else
                await _productRepository.UpdateAttributeAsync(data);

            return RedirectToAction("Edit", new { id = data.ProductID });
        }

        // ================== PHOTO (POST) ==================
     

        [HttpPost]
        public async Task<IActionResult> SavePhoto(ProductPhoto data, IFormFile? uploadPhoto)
        {
            // Logic xử lý file uploadPhoto và lưu vào data.Photo...
            if (data.PhotoID == 0)
                await _productRepository.AddPhotoAsync(data);
            else
                await _productRepository.UpdatePhotoAsync(data);

            return RedirectToAction("Edit", new { id = data.ProductID });
        }
        // ================== DELETE ==================
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var data = await _productRepository.GetAsync(id);
            if (data == null)
                return RedirectToAction("Index");

            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id, string confirm)
        {
            if (await _productRepository.IsUsedAsync(id))
            {
                TempData["Error"] = "Sản phẩm đang được sử dụng!";
                return RedirectToAction("Index");
            }

            await _productRepository.DeleteAsync(id);
            return RedirectToAction("Index");
        }

        // ================== ATTRIBUTE ==================
        public async Task<IActionResult> ListAttributes(int id)
        {
            var data = await _productRepository.ListAttributesAsync(id);
            return View(data);
        }

        public IActionResult AddAttribute(int id)
        {
            ViewBag.ProductID = id;
            return View("EditAttribute", new ProductAttribute());
        }

        public async Task<IActionResult> EditAttribute(int id, long attributeId)
        {
            var data = await _productRepository.GetAttributeAsync(attributeId);
            if (data == null)
                return RedirectToAction("Edit", new { id });

            return View("EditAttribute", data);
        }

        public async Task<IActionResult> DeleteAttribute(int id, long attributeId)
        {
            await _productRepository.DeleteAttributeAsync(attributeId);
            return RedirectToAction("Edit", new { id });
        }

        // ================== PHOTO ==================
        public async Task<IActionResult> ListPhotos(int id)
        {
            var data = await _productRepository.ListPhotosAsync(id);
            return View(data);
        }

        public IActionResult AddPhoto(int id)
        {
            ViewBag.ProductID = id;
            return View("EditPhoto", new ProductPhoto());
        }

        public async Task<IActionResult> EditPhoto(int id, long photoId)
        {
            var data = await _productRepository.GetPhotoAsync(photoId);
            if (data == null)
                return RedirectToAction("Edit", new { id });

            return View("EditPhoto", data);
        }

        public async Task<IActionResult> DeletePhoto(int id, long photoId)
        {
            await _productRepository.DeletePhotoAsync(photoId);
            return RedirectToAction("Edit", new { id });
        }
    }
}