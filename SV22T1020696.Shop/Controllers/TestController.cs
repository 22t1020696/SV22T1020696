using Microsoft.AspNetCore.Mvc;

namespace SV22T1020696.Shop.Controllers
{
    public class TestController : Controller
    {
        public IActionResult Index()
        {
            return Content("TEST OK");
        }
    }
}