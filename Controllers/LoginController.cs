using Microsoft.AspNetCore.Mvc;
using BookManagementApp.Data;
using BookManagementApp.Models;
namespace BookManagementApp.Controllers
{
    public class LoginController : Controller
    {
        private readonly ApplicationDbContext _db;

        public LoginController(ApplicationDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(string username,string password)
        {
            var admin = _db.Admins.FirstOrDefault(a => a.Name == username && a.Password == password);
            if(admin != null)
            {
                HttpContext.Session.SetString("AdminLogin", "true");
                return RedirectToAction("Index", "Book");
            }
            ViewBag.Error = "Invalid username or password";
            return View();
        }

        public IActionResult logout()
        {
            HttpContext.Session.Remove("AdminLogin");
            return RedirectToAction("Index");
        }
    }
}
