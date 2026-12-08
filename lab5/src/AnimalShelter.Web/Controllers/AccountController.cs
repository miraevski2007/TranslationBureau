using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using AnimalShelter.Data.Models;
using Microsoft.AspNetCore.Authorization;

namespace AnimalShelter.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;

        public AccountController(SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager) {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        [HttpGet] public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password) {
            var result = await _signInManager.PasswordSignInAsync(email, password, false, false);
            if (result.Succeeded) return RedirectToAction("Index", "Animals");
            ModelState.AddModelError("", "Неверный логин или пароль");
            return View();
        }

        [HttpGet] public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(string email, string password) {
            if (!string.IsNullOrEmpty(email) && !string.IsNullOrEmpty(password)) {
                var user = new IdentityUser { UserName = email, Email = email };
                var result = await _userManager.CreateAsync(user, password);
                if (result.Succeeded) {
                    // Принудительно назначаем роль User
                    await _userManager.AddToRoleAsync(user, "User");
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction("Index", "Animals");
                }
                foreach(var error in result.Errors) ModelState.AddModelError("", error.Description);
            }
            return View();
        }

        public async Task<IActionResult> Logout() {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }

        [HttpGet] public IActionResult AccessDenied() => View();
    }
}
