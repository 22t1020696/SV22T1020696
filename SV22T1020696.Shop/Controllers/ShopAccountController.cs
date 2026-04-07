using Microsoft.AspNetCore.Mvc;
using SV22T1020696.DataLayers.Interfaces;
using SV22T1020696.Models.Partner;

public class ShopAccountController : Controller
{
    private readonly ICustomerRepository _customerDB;

    public ShopAccountController(ICustomerRepository customerDB)
    {
        _customerDB = customerDB;
    }

    // ================= REGISTER =================
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(Customer model, string confirmPassword)
    {
        if (model.Password != confirmPassword)
        {
            ViewBag.Error = "Mật khẩu không khớp";
            return View(model);
        }

        if (!model.Email.EndsWith("@gmail.com"))
        {
            ViewBag.Error = "Phải dùng Gmail";
            return View(model);
        }

        bool isValid = await _customerDB.ValidateEmailAsync(model.Email);
        if (!isValid)
        {
            ViewBag.Error = "Email đã tồn tại";
            return View(model);
        }

        model.IsLocked = false;

        await _customerDB.AddAsync(model);

        return RedirectToAction("Login");
    }

    // ================= LOGIN =================
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(string email, string password)
    {
        var customer = await _customerDB.GetByEmailAndPasswordAsync(email, password);

        if (customer == null)
        {
            ViewBag.Error = "Sai tài khoản hoặc mật khẩu";
            return View();
        }

        HttpContext.Session.SetString("UserName", customer.CustomerName);
        HttpContext.Session.SetString("Email", customer.Email);
        HttpContext.Session.SetInt32("CustomerID", customer.CustomerID);

        return RedirectToAction("Index", "ShopProduct");
    }

    // ================= PROFILE =================
    public async Task<IActionResult> Profile()
    {
        int? id = HttpContext.Session.GetInt32("CustomerID");
        if (id == null) return RedirectToAction("Login");

        var customer = await _customerDB.GetAsync(id.Value);

        return View(customer);
    }

    // ================= EDIT PROFILE =================
    // GET: ShopAccount/EditProfile
    public async Task<IActionResult> EditProfile()
    {
        int? id = HttpContext.Session.GetInt32("CustomerID");
        if (id == null) return RedirectToAction("Login");

        var customer = await _customerDB.GetAsync(id.Value);
        if (customer == null) return NotFound();

        // Lấy danh sách tỉnh thành từ Business Layer
        ViewBag.Provinces = await SV22T1020696.BusinessLayers.DictionaryDataService.ListProvincesAsync();

        return View(customer);

    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditProfile(Customer model)
    {
        if (!ModelState.IsValid)
        {
            // Debug: Xem lỗi cụ thể trong Debug Output của Visual Studio
            var errors = ModelState.Values.SelectMany(v => v.Errors);
            foreach (var error in errors)
            {
                System.Diagnostics.Debug.WriteLine(error.ErrorMessage);
            }

            ViewBag.Provinces = await SV22T1020696.BusinessLayers.DictionaryDataService.ListProvincesAsync();
            return View(model);
        }

        var customer = await _customerDB.GetAsync(model.CustomerID);
        if (customer == null) return NotFound();

        // Cập nhật thông tin
        customer.ContactName = model.ContactName;
        customer.Phone = model.Phone;
        customer.Address = model.Address;
        customer.Province = model.Province; // Giá trị này bây giờ đã an toàn vì chọn từ List

        bool result = await _customerDB.UpdateAsync(customer);
        if (result)
        {
            TempData["SuccessMessage"] = "Cập nhật hồ sơ thành công!";
            return RedirectToAction("Profile");
        }

        // Nếu DB báo lỗi (như trùng số điện thoại...), load lại List tỉnh thành
        ViewBag.Provinces = await SV22T1020696.BusinessLayers.DictionaryDataService.ListProvincesAsync();
        ModelState.AddModelError("", "Không thể cập nhật vào cơ sở dữ liệu.");
        return View(model);
    }

    // ================= LOGOUT =================
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }

    // ================= CHANGE PASSWORD =================
    // GET: Hiển thị giao diện đổi mật khẩu
    public IActionResult ChangePassword()
    {
        if (HttpContext.Session.GetInt32("CustomerID") == null)
            return RedirectToAction("Login");

        return View();
    }

    // POST: Xử lý lưu mật khẩu mới
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(string oldPassword, string newPassword, string confirmPassword)
    {
        int? customerId = HttpContext.Session.GetInt32("CustomerID");
        if (customerId == null) return RedirectToAction("Login");

        // 1. Kiểm tra đầu vào (giữ nguyên logic của bạn)
        if (string.IsNullOrWhiteSpace(oldPassword) || string.IsNullOrWhiteSpace(newPassword))
        {
            ViewBag.Error = "Vui lòng nhập đầy đủ thông tin.";
            return View();
        }

        if (newPassword != confirmPassword)
        {
            ViewBag.Error = "Xác nhận mật khẩu mới không khớp.";
            return View();
        }

        // 2. Lấy thông tin khách hàng để kiểm tra mật khẩu cũ
        var customer = await PartnerDataService.GetCustomerAsync(customerId.Value);

        if (customer == null || customer.Password != oldPassword)
        {
            ViewBag.Error = "Mật khẩu cũ không chính xác.";
            return View();
        }

        // 3. SỬA TẠI ĐÂY: Gọi hàm đổi mật khẩu chuyên biệt
        bool result = await PartnerDataService.ChangeCustomerPasswordAsync(customerId.Value, newPassword);

        if (result)
        {
            TempData["SuccessMessage"] = "Đổi mật khẩu thành công!";
            return RedirectToAction("Profile");
        }
        else
        {
            ViewBag.Error = "Có lỗi xảy ra khi cập nhật vào CSDL.";
            return View();
        }
    
}

}