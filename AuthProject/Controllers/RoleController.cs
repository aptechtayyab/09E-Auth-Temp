using AuthProject.Data;
using AuthProject.Models;
using AuthProject.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace AuthProject.Controllers
{
    public class RoleController : Controller
    {
        private readonly AppDbContext context;

        public RoleController(AppDbContext context)
        {
            this.context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(RoleVM roleVM)
        {
            if (!ModelState.IsValid)
            {
                return View(roleVM);
            }
            Role role = new Role()
            {
                RoleId = roleVM.RoleId,
                RoleName = roleVM.RoleName,
            };
            context.Roles.Add(role);
            context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
