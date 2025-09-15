using Microsoft.AspNetCore.Mvc;

namespace RestApiDemo.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
