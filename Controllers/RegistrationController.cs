using Microsoft.AspNetCore.Mvc;

namespace UniversalNotes.Controllers
{
    public class RegistrationController : Controller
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