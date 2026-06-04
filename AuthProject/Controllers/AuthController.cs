using AuthProject.Data;
using AuthProject.Models;
using AuthProject.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuthProject.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext context;

        public AuthController(AppDbContext context)
        {
            this.context = context;
        }
        public IActionResult Signup()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Signup(RegisterVM registerVM)
        {
            if (!ModelState.IsValid)
            {
                return View(registerVM);
            }
            var role = context.Roles.FirstOrDefault(role => role.RoleName == "Customer");
            User user = new User()
            {
                UserId = registerVM.UserId,
                UserName = registerVM.UserName,
                UserEmail = registerVM.UserEmail,
                Password =BCrypt.Net.BCrypt.HashPassword(registerVM.Password),
                RoleId = role.RoleId
            };
            context.Users.Add(user);
            context.SaveChanges();
            return RedirectToAction("Signin");
        }
        public IActionResult Signin()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Signin(SignInVM signInVM)
        {
            if (!ModelState.IsValid)
            {
                return View(signInVM);
            }

            var user = context.Users.Include(u => u.Role).FirstOrDefault(user => user.UserEmail == signInVM.UserEmail);

            if(user == null)
            {
                ModelState.AddModelError("", "Account Not Found! Please SignUp First!!!!");
                return View(signInVM);

            }

            bool isVerify = BCrypt.Net.BCrypt.Verify(signInVM.Password, user.Password);

            if (!isVerify)
            {
                ModelState.AddModelError("", "Invalid Credentials!!!");
                return View(signInVM);
            }

            if(user.Role.RoleName == "Admin")
            {
                return RedirectToAction("Dashboard","Admin");
            }
            if(user.Role.RoleName == "Customer")
            {
                return RedirectToAction("Index", "Customer");
            }


            return View(signInVM);
        }
    }
}
