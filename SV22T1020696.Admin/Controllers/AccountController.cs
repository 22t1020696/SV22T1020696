using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020696.Admin.AppCodes;
using SV22T1020696.BusinessLayers;
using SV22T1020696.Models.Security;
using System.Threading.Tasks;

namespace SV22T1020258.Admin.Controllers
{
    [Authorize] // Mặc định tất cả các hàm đều phải đăng nhập
    public class AccountController : Controller
    {
        /// <summary>
        /// Giao diện trang đăng nhập (PHẢI CÓ HÀM NÀY)
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        /// <summary>
        /// Xử lý đăng nhập khi người dùng nhấn nút
        /// </summary>
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string username, string password)
        {
            ViewBag.Username = username;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("Error", "Vui lòng nhập đầy đủ thông tin");
                return View();
            }

            // Gọi Service để kiểm tra tài khoản
            var userAccount = await HRDataService.AuthorizeAsync(username, password);

            if (userAccount == null)
            {
                ModelState.AddModelError("Error", "Đăng nhập thất bại. Sai tài khoản hoặc mật khẩu");
                return View();
            }

            // Ánh xạ dữ liệu
            var userData = new WebUserData()
            {
                UserId = userAccount.UserId,
                UserName = userAccount.UserName,
                DisplayName = userAccount.DisplayName,
                Email = userAccount.Email,
                Photo = userAccount.Photo,
                Roles = userAccount.RoleNames?.Split(',')
                                             .Select(r => r.Trim())
                                             .ToList() ?? new List<string>()
            };

            var principal = userData.CreatePrincipal();

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// Đăng xuất
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Clear();
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }
        /// <summary>
        /// Giao diện trang đổi mật khẩu
        /// </summary>
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }

        /// <summary>
        /// Xử lý đổi mật khẩu
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(string oldPassword, string newPassword, string confirmPassword)
        {
            // 1. Kiểm tra dữ liệu đầu vào
            if (string.IsNullOrWhiteSpace(oldPassword) || string.IsNullOrWhiteSpace(newPassword))
            {
                ModelState.AddModelError("Error", "Vui lòng nhập đầy đủ mật khẩu cũ và mới");
                return View();
            }
            if (newPassword != confirmPassword)
            {
                ModelState.AddModelError("Error", "Xác nhận mật khẩu mới không khớp");
                return View();
            }

            // 2. Lấy tên đăng nhập của người dùng đang truy cập từ định danh (User.Identity)
            string userName = User.GetUserData()?.UserName ?? "";

            // 3. Gọi Service để thực hiện đổi mật khẩu
            // Giả sử HRDataService của bạn có hàm ChangePassword (trả về bool)
            bool result = await HRDataService.ChangePasswordAsync(userName, oldPassword, newPassword);

            if (!result)
            {
                ModelState.AddModelError("Error", "Đổi mật khẩu thất bại. Có thể mật khẩu cũ không đúng.");
                return View();
            }

            // 4. Đổi thành công: Đăng xuất và bắt đăng nhập lại (hoặc thông báo thành công)
            TempData["Message"] = "Đổi mật khẩu thành công. Vui lòng đăng nhập lại.";
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }
    }
}