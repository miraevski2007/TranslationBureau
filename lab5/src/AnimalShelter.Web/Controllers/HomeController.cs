using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
namespace AnimalShelter.Web.Controllers
{
    public class HomeController : Controller
    {
        [AllowAnonymous]
        public IActionResult Index() => RedirectToAction("Login", "Account");

        public IActionResult Error() => View();
    }
}
