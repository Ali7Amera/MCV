using Microsoft.AspNetCore.Mvc;
using MVCTask.Models;

namespace MVCTask.Controllers
{
    public class AccountController : Controller
    {
        // GET: /Account/Register
        public IActionResult Register() => View();

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // هنا بيتم حفظ المستخدم (مثلاً في DB)
            TempData["Success"] = $"Welcome {model.FullName}! Your account has been created.";
            return RedirectToAction("Index", "Home");
        }

        // GET: /Account/Login
        public IActionResult Login() => View();
    }
}
