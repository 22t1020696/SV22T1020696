using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SV22T1020696.Admin.AppCodes;
using SV22T1020696.BusinessLayers;
using SV22T1020696.Models.Common;
using SV22T1020696.Models.HR;

namespace SV22T1020696.Admin.Controllers
{
    //[Authorize(Roles = WebUserRoles.Administrator)]
    /// <summary>
    /// Cung cấp các chức năng quản lý của nhân viên
    /// Tìm kiếm và hiển thị danh sách nhân viên
    /// Bổ sung nhân viên mới
    /// Cập nhật thông tin 1 nhân viên
    /// Xóa 1 nhân viên
    /// Phân quyền cho nhân viên
    /// </summary>
    /// <param name="id"> Mã nhân viên cần Xóa mật khâu</param>
    public class EmployeeController : Controller
    {
        /// <summary>
        /// Tên biến lưu điều kiện tìm kiếm nhân viên
        /// </summary>
        private const string EMPLOYEE_SEARCH = "EmployeeSearchInput";

        /// <summary>
        /// Hiển thị trang danh sách nhân viên
        /// </summary>
        public async Task<IActionResult>Index()
        {
            var input = ApplicationContext.GetSessionData<PaginationSearchInput>(EMPLOYEE_SEARCH);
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
        /// Thực hiện tìm kiếm nhân viên
        /// </summary>
        public async Task<IActionResult> Search(PaginationSearchInput input)
        {
           
            var result = await HRDataService.ListEmployeesAsync(input);
            ApplicationContext.SetSessionData(EMPLOYEE_SEARCH, input);
            return View(result);
        }
        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung nhân viên";
            var model = new Employee()
            {
                EmployeeID = 0,
                IsWorking = true
            };
            return View("Edit", model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Title = "Cập nhật thông tin nhân viên";
            var model = await HRDataService.GetEmployeeAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            return View("Edit", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveData(Employee data, IFormFile? uploadPhoto)
        {
            try
            {
                ViewBag.Title = data.EmployeeID == 0 ? "Bổ sung nhân viên" : "Cập nhật thông tin nhân viên";

                //Kiểm tra dữ liệu đầu vào: FullName và Email là bắt buộc, Email chưa được sử dụng bởi nhân viên khác
                if (string.IsNullOrWhiteSpace(data.FullName))
                    ModelState.AddModelError(nameof(data.FullName), "Vui lòng nhập họ tên nhân viên");

                if (string.IsNullOrWhiteSpace(data.Email))
                    ModelState.AddModelError(nameof(data.Email), "Vui lòng nhập email nhân viên");
                else if (!await HRDataService.ValidateEmployeeEmailAsync(data.Email, data.EmployeeID))
                    ModelState.AddModelError(nameof(data.Email), "Email đã được sử dụng bởi nhân viên khác");

                if (!ModelState.IsValid)
                    return View("Edit", data);

                //Xử lý upload ảnh
                if (uploadPhoto != null)
                {
                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(uploadPhoto.FileName)}";
                    var filePath = Path.Combine(ApplicationContext.WWWRootPath, "images/employees", fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await uploadPhoto.CopyToAsync(stream);
                    }
                    data.Photo = fileName;
                }

                //Tiền xử lý dữ liệu trước khi lưu vào database
                if (string.IsNullOrEmpty(data.Address)) data.Address = "";
                if (string.IsNullOrEmpty(data.Phone)) data.Phone = "";
                if (string.IsNullOrEmpty(data.Photo)) data.Photo = "nophoto.png";

                //Lưu dữ liệu vào database (bổ sung hoặc cập nhật)
                if (data.EmployeeID == 0)
                {
                    await HRDataService.AddEmployeeAsync(data);
                }
                else
                {
                    await HRDataService.UpdateEmployeeAsync(data);
                }
                return RedirectToAction("Index");
            }
            catch //(Exception ex)
            {
                //TODO: Ghi log lỗi căn cứ vào ex.Message và ex.StackTrace
                ModelState.AddModelError(string.Empty, "Hệ thống đang bận hoặc dữ liệu không hợp lệ. Vui lòng kiểm tra dữ liệu hoặc thử lại sau");
                return View("Edit", data);
            }
        }
        public async Task<IActionResult> Delete(int id)
        {
            var model = await HRDataService.GetEmployeeAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            ViewBag.Title = "Xóa nhân viên";
            return View(model); // dùng Delete.cshtml
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Employee data)
        {
            try
            {
                // 🔥 FIX: nếu ID = 0 thì lấy lại từ Request
                int employeeID = data.EmployeeID;

                if (employeeID == 0 && Request.Form.ContainsKey("EmployeeID"))
                {
                    int.TryParse(Request.Form["EmployeeID"], out employeeID);
                }

                if (employeeID == 0)
                {
                    ModelState.AddModelError("", "Không xác định được nhân viên cần xóa");
                    return View(data);
                }

                // 🔥 kiểm tra đang sử dụng
                if (await HRDataService.IsUsedEmployeeAsync(employeeID))
                {
                    ModelState.AddModelError("", "Nhân viên đang được sử dụng, không thể xóa");
                    return View(data);
                }

                bool result = await HRDataService.DeleteEmployeeAsync(employeeID);

                if (!result)
                {
                    ModelState.AddModelError("", "Xóa thất bại");
                    return View(data);
                }

                return RedirectToAction("Index");
            }
            catch
            {
                ModelState.AddModelError("", "Hệ thống lỗi khi xóa");
                return View(data);
            }
        }
        // =======================
        // CHANGE PASSWORD (GET)
        // =======================
        public async Task<IActionResult> ChangePassword(int id)
        {
            var model = await HRDataService.GetEmployeeAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            ViewBag.Title = "Đổi mật khẩu nhân viên";
            return View(model);
        }

        // =======================
        // CHANGE PASSWORD (POST)
        // =======================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(int employeeID, string newPassword, string confirmPassword)
        {
            var employee = await HRDataService.GetEmployeeAsync(employeeID);
            if (employee == null)
                return RedirectToAction("Index");

            ViewBag.Title = "Đổi mật khẩu nhân viên";

            // ===== VALIDATE =====
            if (string.IsNullOrWhiteSpace(newPassword))
                ModelState.AddModelError("newPassword", "Mật khẩu mới không được để trống");

            if (newPassword != confirmPassword)
                ModelState.AddModelError("confirmPassword", "Xác nhận mật khẩu không đúng");

            if (!ModelState.IsValid)
                return View(employee);

            // ===== SAVE =====
            bool result = await HRDataService.ChangeEmployeePasswordAsync(employeeID, newPassword);

            if (!result)
            {
                ModelState.AddModelError("", "Đổi mật khẩu thất bại");
                return View(employee);
            }

            TempData["Success"] = "Đổi mật khẩu thành công!";
            return RedirectToAction("Index");
        }
        // GET
        public async Task<IActionResult> ChangeRole(int id)
        {
            var emp = await HRDataService.GetEmployeeAsync(id);
            if (emp == null) return RedirectToAction("Index");

            var roles = await HRDataService.GetAllRolesAsync();
            var userRoles = await HRDataService.GetRolesOfEmployeeAsync(id);

            var model = new EmployeeRoleViewModel()
            {
                EmployeeID = emp.EmployeeID,
                FullName = emp.FullName,
                Email = emp.Email,
                IsWorking = emp.IsWorking,
                Roles = roles.Select(r => new RoleItem
                {
                    RoleID = r.RoleID,
                    RoleName = r.RoleName,
                    Description = r.Description,
                    IsSelected = userRoles.Contains(r.RoleID)
                }).ToList()
            };

            return View(model);
        }

        // POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeRole(EmployeeRoleViewModel model)
        {
            var selectedRoles = model.Roles
                .Where(r => r.IsSelected)
                .Select(r => r.RoleID)
                .ToList();

            bool result = await HRDataService.UpdateEmployeeRolesAsync(model.EmployeeID, selectedRoles);

            if (!result)
            {
                ModelState.AddModelError("", "Lưu phân quyền thất bại");
                return View(model);
            }

            TempData["Success"] = "Cập nhật quyền thành công!";
            return RedirectToAction("Index");
        }
        
    }
}
