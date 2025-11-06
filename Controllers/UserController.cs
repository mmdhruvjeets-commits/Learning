using BookManagementApp.Models;
using BookManagementApp.Data;
using Microsoft.AspNetCore.Mvc;

namespace BookManagementApp.Controllers
{
    public class UserController : Controller
    {
        private readonly ApplicationDbContext _db;

        public UserController(ApplicationDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            return RedirectToAction("Login");
        }


        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(User user)
        {
            if (!ModelState.IsValid)
            {
                return View(user); 
            }

            _db.Users.Add(user);
            _db.SaveChanges();

            TempData["success"] = "User Registered Successfully!";
            return RedirectToAction("Login");
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string phoneNo, string password)
        {
            var user = _db.Users
                .FirstOrDefault(u => u.PhoneNo == phoneNo && u.Password == password);

            if (user == null)
            {
                ViewBag.Error = "Invalid Login Details";
                return View();
            }

            HttpContext.Session.SetString("UserName", user.Name);

            return RedirectToAction("Index", "Book");
        }

    }
}
