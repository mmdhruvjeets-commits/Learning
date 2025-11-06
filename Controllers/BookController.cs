using BookManagementApp.Models;
using BookManagementApp.Data;
using Microsoft.AspNetCore.Mvc;
namespace BookManagementApp.Controllers
{
    public class BookController : Controller
    {
        private readonly ApplicationDbContext _db;

        public BookController(ApplicationDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("AdminLogin") != "true")
            {
                return RedirectToAction("Index","Login");
            }
            var books = _db.Books.ToList();
            return View(books);
        }

        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("AdminLogin") != "true")
            {
                return RedirectToAction("Index", "Login");
            }
            return View();
        }

        [HttpPost]
        public IActionResult Create(Book books)
        {
            if (HttpContext.Session.GetString("AdminLogin") != "true")
            {
                return RedirectToAction("Index", "Login");
            }
            if (ModelState.IsValid) 
            {
                _db.Books.Add(books);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(books);
        }

        public IActionResult Edit(int id)
        {
            if (HttpContext.Session.GetString("AdminLogin") != "true")
            {
                return RedirectToAction("Index", "Login");
            }
            var book = _db.Books.Find(id);
            if(book==null)
            {
                return NotFound();
            }
            return View(book);
        }

        [HttpPost]
        public IActionResult Edit(Book books)
        {
            if (HttpContext.Session.GetString("AdminLogin") != "true")
            {
                return RedirectToAction("Index", "Login");
            }
            if (ModelState.IsValid)
            {
                _db.Books.Update(books);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(books);
        }

        public IActionResult Delete(int id)
        {
            if (HttpContext.Session.GetString("AdminLogin") != "true")
            {
                return RedirectToAction("Index", "Login");
            }
            var books = _db.Books.Find(id);
            if(books == null)
            {
                return NotFound();
            }
            return View(books);
        }

        [HttpPost]
        public IActionResult Delete(int id, Book b)
        {
            if (HttpContext.Session.GetString("AdminLogin") != "true")
            {
                return RedirectToAction("Index", "Login");
            }
            var book = _db.Books.Find(id);
            if(book == null)
            {
                return NotFound();
            }

            _db.Books.Remove(book);
            _db.SaveChanges();
            return RedirectToAction("Index");
        }


    }
}
         