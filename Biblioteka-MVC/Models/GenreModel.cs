using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Biblioteka_MVC.Models
{
    // Model gatunku książki z obsługą podgatunków (drzewo wielopoziomowe)
    public class Genre
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "Nazwa gatunku")]
        [Required(ErrorMessage = "Nazwa gatunku jest wymagana")]
        [StringLength(100)]
        public string Name { get; set; }

        // Gatunek nadrzędny (null = gatunek główny)
        [Display(Name = "Gatunek nadrzędny")]
        public int? ParentGenreId { get; set; }

        [ForeignKey("ParentGenreId")]
        [Display(Name = "Gatunek nadrzędny")]
        public virtual Genre ParentGenre { get; set; }

        // Podgatunki
        [Display(Name = "Podgatunki")]
        public virtual ICollection<Genre> SubGenres { get; set; } = new List<Genre>();

        // Książki przypisane do gatunku
        public virtual ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
