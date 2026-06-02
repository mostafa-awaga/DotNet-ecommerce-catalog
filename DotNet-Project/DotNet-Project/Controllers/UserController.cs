using DotNet_Project.Context;
using DotNet_Project.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DotNet_Project.Controllers
{
    public class UserController : Controller
    {
        private readonly MyContext db;

        public UserController(MyContext context)
        {
            db = context;
        }

        // GET: User/Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // POST: User/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(User user)
        {
            // Check if email already exists
            if (db.Users.Any(u => u.Email == user.Email))
            {
                ModelState.AddModelError("Email", "This email is already registered.");
                return View(user);
            }

            if (ModelState.IsValid)
            {
                db.Users.Add(user);
                db.SaveChanges();

                // بعد التسجيل، يروح لصفحة Login
                return RedirectToAction("Login");
            }

            return View(user);
        }

        // GET: User/Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: User/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string email, string password)
        {
            var user = db.Users.FirstOrDefault(u => u.Email == email && u.Password == password);
            if (user != null)
            {
                // تخزين البريد في Session
                HttpContext.Session.SetString("UserEmail", user.Email);

                // بعد تسجيل الدخول الناجح، يروح لصفحة المنتجات
                return RedirectToAction("Index", "Product");
            }

            ViewBag.Error = "Invalid Email or Password";
            return View();
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
