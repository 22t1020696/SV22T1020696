using Microsoft.AspNetCore.Mvc;
using SV22T1020696.BusinessLayers;
using SV22T1020696.Models.Cart;
using SV22T1020696.Models.Catalog;
using SV22T1020696.Models.Common;
using SV22T1020696.Shop.Services;
namespace SV22T1020696.Shop.Controllers
{
    public class ShopProductController : Controller
    {
        // ===== DANH SÁCH + TÌM KIẾM =====
        public async Task<IActionResult> Index(ProductSearchInput input)
        {
            if (input.Page <= 0) input.Page = 1;
            if (input.PageSize <= 0) input.PageSize = 8;

            // 🔥 LOAD CATEGORY
            var categoryResult = await CatalogDataService.ListCategoriesAsync(
                new PaginationSearchInput()
                {
                    Page = 1,
                    PageSize = 100
                });

            ViewBag.Categories = categoryResult.DataItems;

            // 🔥 LOAD PRODUCT
            var result = await CatalogDataService.ListProductsAsync(input);

            // 🔥 MAP sang ProductSearchResult
            var model = new ProductSearchResult()
            {
                Page = input.Page,
                PageSize = input.PageSize,
                SearchValue = input.SearchValue,
                CategoryID = input.CategoryID,
                SupplierID = input.SupplierID,
                MinPrice = input.MinPrice,
                MaxPrice = input.MaxPrice,

                RowCount = result.RowCount,
                DataItems = result.DataItems
            };

            return View(model);
        }

        // ===== CHI TIẾT =====
        public async Task<IActionResult> Details(int id)
        {
            var product = await CatalogDataService.GetProductAsync(id);
            if (product == null)
                return RedirectToAction("Index");

            product.Attributes = await CatalogDataService.ListAttributesAsync(id);
            product.Photos = await CatalogDataService.ListPhotosAsync(id);

            // 🔥 gán category vào product
            product.Category = await CatalogDataService.GetCategoryAsync(product.CategoryID ?? 0);

            product.Supplier = await CatalogDataService.GetSupplierAsync(product.SupplierID ?? 0);
            return View(product);
        }


        [HttpGet]
        public IActionResult GetCartItems()
        {
            var cart = ShoppingCartService.GetShoppingCart(HttpContext);

            var result = new
            {
                count = cart.Sum(x => x.Quantity),
                items = cart.Select(x => new {
                    x.ProductID,
                    x.ProductName,
                    x.Photo,
                    x.Quantity,
                    x.SalePrice
                })
            };

            return Json(result);
        }
        [HttpPost]
        public IActionResult AddToCart(int productID, int quantity, decimal salePrice, string productName = "", string unit = "", string photo = "")
        {
            var item = new CartItem()
            {
                ProductID = productID,
                Quantity = quantity,
                SalePrice = salePrice,
                ProductName = productName,
                Unit = unit,
                Photo = string.IsNullOrEmpty(photo) ? "nophoto.png" : photo
            };

            ShoppingCartService.AddItemToCart(HttpContext, item);
            return Json(new { code = 1, message = "Thêm giỏ hàng thành công" });
        }

        public IActionResult ShowCart()
        {
            var cart = ShoppingCartService.GetShoppingCart(HttpContext);
            return View(cart);
        }

        [HttpPost]
        public IActionResult UpdateCartItem(int productID, int quantity, decimal salePrice)
        {
            ShoppingCartService.UpdateCartItem(HttpContext, productID, quantity, salePrice);
            return Json(new { code = 1 });
        }

        [HttpPost]
        public IActionResult DeleteCartItem(int productID)
        {
            ShoppingCartService.RemoveCartItem(HttpContext, productID);
            return Json(new { code = 1 });
        }

        [HttpPost]
        public IActionResult ClearCart()
        {
            ShoppingCartService.ClearCart(HttpContext);
            return Json(new { code = 1 });
        }
    }
}