using Microsoft.AspNetCore.Mvc;

namespace SalesManagementApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();
    }
}