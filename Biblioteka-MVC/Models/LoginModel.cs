using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Biblioteka_MVC.Models
{
    // Model używany na stronie logowania
    public class LoginModel
    {
        // Email konta
        [Display(Name = "Email")]
        [Required(ErrorMessage = "Email jest wymagany.")]
        public string Email { get; set; }

        // Hasło
        [Display(Name = "Hasło")]
        [Required(ErrorMessage = "Hasło jest wymagane")]
        public string Password { get; set; }
    }
}