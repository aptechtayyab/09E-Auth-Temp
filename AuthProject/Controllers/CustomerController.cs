using Microsoft.AspNetCore.Mvc;

namespace AuthProject.Controllers
{
    public class CustomerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
