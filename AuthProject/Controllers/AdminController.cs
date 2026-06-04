using Microsoft.AspNetCore.Mvc;

namespace AuthProject.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }
    }
}
