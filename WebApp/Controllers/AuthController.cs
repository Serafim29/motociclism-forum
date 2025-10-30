using Microsoft.AspNetCore.Mvc;
using WebApp.Models;
using WebApp.Models.ViewModels;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;
using Microsoft.AspNetCore.Http;

namespace WebApp.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }
        
        public IActionResult Login() => View();

        public IActionResult Register() => View();
        
        public IActionResult Logout() => View();

                [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult LogoutPost()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == model.LoginEmail || u.Login == model.LoginEmail);

            if (user == null)
            {
                ModelState.AddModelError("Password" , "Invalid login/email or password.");
                return View(model);
            }
            bool passwordValid= BCrypt.Net.BCrypt.Verify(model.Password, user.Password);
            if (!passwordValid)
            {
                ModelState.AddModelError("Password" , "Invalid login/email or password.");
                return View(model);
            }
            HttpContext.Session.SetInt32 ("UserId", user.Id);
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            if (await _context.Users.AnyAsync(u => u.Email == model.Email || u.Login == model.Login))
            {
                ModelState.AddModelError("", "Email or login already exists");
                return View(model);
            }

            var user = new User
            {
                Login = model.Login,
                Email = model.Email
            };

            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(model.Password);

            user.Password = hashedPassword;

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return RedirectToAction("Login");
        }

    }
}