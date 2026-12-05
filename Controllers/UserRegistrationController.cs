using Microsoft.AspNetCore.Mvc;

namespace UniversalNotes.Controllers
{
    public class UserRegistrationController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult RegistrationNewUser()
        {
            return View();
        }
    }
}