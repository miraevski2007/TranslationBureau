using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;

namespace AnimalShelter.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        public UsersController(UserManager<IdentityUser> userManager) { _userManager = userManager; }

        public async Task<IActionResult> Index() {
            var users = _userManager.Users.ToList();
            var model = new List<(IdentityUser User, IList<string> Roles)>();
            foreach (var user in users) {
                var roles = await _userManager.GetRolesAsync(user);
                model.Add((user, roles));
            }
            return View(model);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(string email, string password, string role) {
            if (!string.IsNullOrEmpty(email) && !string.IsNullOrEmpty(password)) {
                var user = new IdentityUser { UserName = email, Email = email };
                var result = await _userManager.CreateAsync(user, password);
                if (result.Succeeded) {
                    if (!string.IsNullOrEmpty(role)) await _userManager.AddToRoleAsync(user, role);
                    return RedirectToAction(nameof(Index));
                }
                foreach(var error in result.Errors) ModelState.AddModelError("", error.Description);
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Delete(string id) {
            var user = await _userManager.FindByIdAsync(id);
            if (user != null && user.Email != "admin@mail.com") {
                await _userManager.DeleteAsync(user);
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> ChangeRole(string id, string newRole) {
            var user = await _userManager.FindByIdAsync(id);
            if (user != null) {
                var currentRoles = await _userManager.GetRolesAsync(user);
                await _userManager.RemoveFromRolesAsync(user, currentRoles);
                await _userManager.AddToRoleAsync(user, newRole);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
