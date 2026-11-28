using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Biblioteka_MVC.Models
{
    // Model Użytkownika
    public class User
    {
        // Id Użytkownika
        [Key]
        public int Id { get; set; }


        // Imię użytkownika
        [Display(Name = "Imię")]
        [Required(ErrorMessage = "Imię użytkownika jest wymagane.")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Imię ma od 1 do 100 znaków.")]
        public string Name { get; set; }

        // Nazwisko użytkownika
        [Display(Name = "Nazwisko")]
        [Required(ErrorMessage = "Nazwisko jest wymagana.")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Nazwisko ma od 1 do 100 znaków.")]
        public string Surname { get; set; }

        // Email użytkownika
        [Display(Name = "Email")]
        [Required(ErrorMessage = "Email jest wymagany.")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Email ma od 1 do 100 znaków.")]
        public string Email { get; set; }

        // Zahashowane hasło
        [Display(Name = "Hasło")]
        [Required(ErrorMessage = "Hasło jest wymagane")]
        public byte[] Password { get; set; }

        // Role użytkownika
        //public ICollection<Role> Roles { get; set; } = new List<Role>();
    }
}