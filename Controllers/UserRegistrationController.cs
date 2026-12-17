using Microsoft.AspNetCore.Mvc;
using UniversalNotes.Models;
using UniversalNotes.ViewModels;

namespace UniversalNotes.Controllers
{
    public class UserRegistrationController : Controller
    {
        ApplicationContext db;

        public UserRegistrationController(ApplicationContext context)
        {
            db = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult RegistrationNewUser(UserViewModel userViewModel)
        {
            User user = new User();

            user.Login = userViewModel.Login;
            user.Password = userViewModel.Password;
            user.Keyword = userViewModel.Keyword;

            db.Users.Add(user);
            db.SaveChanges();

            return RedirectToAction("Index", "Home");
        }
    }
}