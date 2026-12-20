using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Biblioteka_MVC.Models
{
    // Model autora
    public class Author
    {
        // Id autora
        [Key]
        public int Id { get; set; }


        // Imię autora
        [Display(Name = "Imię")]
        [Required(ErrorMessage = "Imię jest wymagane")]
        public string Name { get; set; }

        // Nazwisko autora
        [Display(Name = "Nazwisko")]
        [Required(ErrorMessage = "Nazwisko jest wymagane")]
        public string Surname { get; set; }

        // Adres obrazu autora
        [Display(Name = "Adres obrazu")]
        public string ImageUrl { get; set; }

        // Książki autora
        public virtual ICollection<Book> Books { get; set; } = new List<Book>();
    }
}