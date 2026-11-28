using Biblioteka_MVC.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Biblioteka_MVC.Controllers
{
    public class LoginController : Controller
    {
        private readonly LibraryDatabaseContext _context = new LibraryDatabaseContext();

        // GET: Login
        public ActionResult Index(string returnUrl = null)
        {
            // Logowanie przkierowuje na poprzednią stronę
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // POST: Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Index(LoginModel loginData, string returnUrl = null)
        {
            // Kod logowania będzie tutaj

            // Jeśli podano returnLogin, użytkownik zostanie tam przekierowany po zalogowaniu
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        // GET: Logout
        // Wylogowuje użytkownika
        [Route("/Logout")]
        public async Task<ActionResult> Logout(string returnUrl = null)
        {
            // Kod wylogowania tutaj

            // Jeśli podano returnLogin, użytkownik zostanie tam przekierowany po wylogowaniu
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }
    }
}
