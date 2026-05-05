using Microsoft.AspNetCore.Mvc;
using myproject.Models;
using System.Collections.Generic;
using System.Linq;

namespace myproject.Controllers
{
    public class AccountController : Controller
    {
        // لستة ثابتة بتفضل شايلة البيانات طول ما البرنامج شغال
        private static List<RegisterViewModel> _users = new List<RegisterViewModel>
        {
            new RegisterViewModel { Email = "yasmin@mansoura.com" },
            new RegisterViewModel { Email = "admin@test.com" }
        };

        // عرض الجدول
        public IActionResult Index()
        {
            return View(_users);
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                _users.Add(model); // إضافة مستخدم جديد فعلياً للستة
                return RedirectToAction("Index");
            }
            return View(model);
        }

        // صفحة التعديل (بناخد الإيميل القديم عشان ندور عليه)
        [HttpGet]
        public IActionResult Edit(string email)
        {
            var user = _users.FirstOrDefault(u => u.Email == email);
            if (user == null) return NotFound();
            
            ViewBag.OldEmail = email;
            return View();
        }

        // تنفيذ التعديل فعلياً
        [HttpPost]
        public IActionResult Edit(string oldEmail, string newEmail)
        {
            var user = _users.FirstOrDefault(u => u.Email == oldEmail);
            if (user != null)
            {
                user.Email = newEmail; // تغيير الإيميل في اللستة
            }
            return RedirectToAction("Index");
        }

        // تنفيذ الحذف فعلياً
        public IActionResult Delete(string email)
        {
            var user = _users.FirstOrDefault(u => u.Email == email);
            if (user != null)
            {
                _users.Remove(user); // مسح من اللستة
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            if (_users.Any(u => u.Email == email) && password == "123456")
            {
                return RedirectToAction("Index");
            }
            ViewBag.ErrorMessage = "Invalid Login!";
            return View();
        }
    }
}