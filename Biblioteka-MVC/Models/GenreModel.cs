using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Biblioteka_MVC.Models
{
    // Model gatunku książki
    public class Genre
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "Nazwa gatunku")]
        [Required(ErrorMessage = "Nazwa gatunku jest wymagana")]
        [StringLength(100)]
        public string Name { get; set; }

        // Książki przypisane do gatunku
        public virtual ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
