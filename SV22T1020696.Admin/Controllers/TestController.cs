using SV22T1020696.Models.Common;
using Microsoft.AspNetCore.Mvc;
using SV22T1020696.DataLayers.SQLServer;

namespace SV22T1020696.Admin.Controllers
{
    public class TestController : Controller
    {
            public async Task<IActionResult> Index(int page = 1, int pageSize = 10, string searchValue = "")
            {
                var input = new PaginationSearchInput()
                {
                    Page = page,
                    PageSize = pageSize,
                    SearchValue = searchValue
                };

                string connectionString = "Server=ADMIN-PC\\NHILE;Database=LiteCommerceDB;Trusted_Connection=True;TrustServerCertificate=True";
                var repo = new EmployeeRepository(connectionString);
                var data = await repo.ListAsync(input);
                return Json(data);
            }
    }
}
