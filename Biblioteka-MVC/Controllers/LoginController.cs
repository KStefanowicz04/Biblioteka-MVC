using Biblioteka_MVC.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using Microsoft.Owin;

namespace Biblioteka_MVC.Controllers
{
    public class LoginController : Controller
    {
        private readonly LibraryDatabaseContext _context = new LibraryDatabaseContext();

        private ApplicationSignInManager _signInManager;
        private ApplicationUserManager _userManager;

        //public LoginController(ApplicationUserManager userManager, ApplicationSignInManager signInManager)
        //{
        //    UserManager = userManager;
        //    SignInManager = signInManager;
        //}

        public ApplicationSignInManager SignInManager
        {
            get
            {
                return _signInManager ?? HttpContext.GetOwinContext().Get<ApplicationSignInManager>();
            }
            private set
            {
                _signInManager = value;
            }
        }

        public ApplicationUserManager UserManager
        {
            get
            {
                return _userManager ?? HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>();
            }
            private set
            {
                _userManager = value;
            }
        }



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
            if (!ModelState.IsValid)
            {
                return View(loginData);
            }

            // User po jego Emailu
            var user = _context.Users.SingleOrDefault(u => u.Email == loginData.Email);

            // Dany User nie istnieje
            if (user == null)
            {
                ModelState.AddModelError("", "Nieprawidłowy Email");
                return View(loginData);
            }

            // Hashowanie hasła podanego przy logowaniu
            var HashedPassword = HashPassword(loginData.Password);

            // Porównanie podanego hasła z hasłem w bazie danych
            if (HashedPassword.SequenceEqual(user.Password) == false)
            {
                ModelState.AddModelError("", "Nieprawidłowe hasło");
                return View(loginData);
            }

            // Logowanie poprzez SignInManager
            //var result = await SignInManager.PasswordSignInAsync(loginData.Email, loginData.Password, true, shouldLockout: false);
            var identity = new ClaimsIdentity(DefaultAuthenticationTypes.ApplicationCookie);

            identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, user.Email));
            identity.AddClaim(new Claim(ClaimTypes.Name, user.Email));

            HttpContext.GetOwinContext().Authentication.SignIn(new AuthenticationProperties { IsPersistent = false }, identity);


            // Jeśli podano returnLogin, użytkownik zostanie tam przekierowany po zalogowaniu
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        // Funkcja do hashowania hasła
        public static byte[] HashPassword(string password)
        {
            using (var sha = SHA256.Create())
            {
                return sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            }
        }

        // GET: Logout
        // Wylogowuje użytkownika
        [Route("/Logout")]
        public async Task<ActionResult> Logout(string returnUrl = null)
        {
            // Usunięcie ciasteczka
            HttpContext.GetOwinContext().Authentication.SignOut(DefaultAuthenticationTypes.ApplicationCookie);


            // Jeśli podano returnLogin, użytkownik zostanie tam przekierowany po wylogowaniu
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }
    }
}
