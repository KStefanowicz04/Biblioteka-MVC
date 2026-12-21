using Biblioteka_MVC.Models;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Biblioteka_MVC.Controllers
{
    public class RegisterController : Controller
    {
        private readonly LibraryDatabaseContext _context = new LibraryDatabaseContext();

        // GET: Register
        public async Task<ActionResult> Index()
        {
            return View();
        }

        // POST: Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Index(RegisterModel registerModel)
        {
            if (!ModelState.IsValid)
                return View(registerModel);

            var user = new User
            {
                Name = registerModel.Name,
                Surname = registerModel.Surname,
                Email = registerModel.Email,
                Password = HashPassword(registerModel.Password)
                //Roles = new List<Role> { }  // Lista ról użytkownika, jeszcze tego nie ma
            };

            // Dodanie użytkownika do bazy
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Login");
        }

        // Funkcja do hashowania hasła
        public static byte[] HashPassword(string password)
        {
            using (var sha = SHA256.Create())
            {
                return sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            }
        }

        // GET: Rejestracja/Sukces
        public async Task<ActionResult> Sukces()
        {
            return View();
        }
    }
}