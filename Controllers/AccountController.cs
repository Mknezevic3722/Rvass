using Microsoft.AspNetCore.Mvc;
using RVASS.Data;
using RVASS.Models;
using RVASS.ViewModels;

namespace RVASS.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string hashedPassword =
                BCrypt.Net.BCrypt.HashPassword(model.Password);

            User user = new User
            {
                Username = model.Username,
                Email = model.Email,
                PasswordHash = hashedPassword
            };

            _context.Users.Add(user);

            _context.SaveChanges();

            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            var user = _context.Users
                .FirstOrDefault(x => x.Email == model.Email);

            if (user == null)
            {
                ViewBag.Error = "User not found";

                return View();
            }

            bool isPasswordCorrect =
                BCrypt.Net.BCrypt.Verify(
                    model.Password,
                    user.PasswordHash);

            if (!isPasswordCorrect)
            {
                ViewBag.Error = "Wrong password";

                return View();
            }

            HttpContext.Session.SetInt32(
                "UserId",
                user.Id);

            HttpContext.Session.SetString(
                "Username",
                user.Username);

            return RedirectToAction(
                "Index",
                "Home");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Login");
        }
    }
}