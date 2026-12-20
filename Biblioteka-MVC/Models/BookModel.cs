using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Biblioteka_MVC.Models
{
    // Model książki
    public class Book
    {
        // Id książki
        [Key]
        public int Id { get; set; }


        // Tytuł książki     
        [Display(Name = "Tytuł")]
        [Required(ErrorMessage = "Tytuł jest wymagany")]
        public string Title { get; set; }

        // Autor/Autorzy Książki
        [Display(Name = "Autorzy")]
        public virtual ICollection<Author> Authors { get; set; } = new List<Author>();

        // Data wydanai książki
        [Display(Name = "Data wydania")]
        [Required(ErrorMessage = "Data wydania jest wymagana")]
        [DataType(DataType.Date)]
        public DateTime PublishingDate { get; set; }

        // Numer ISBN
        [Display(Name = "Numer ISBN")]
        [Required(ErrorMessage = "Numer ISBN jest wymagany")]
        public string ISBN { get; set; }

        [Display(Name = "Adres obrazu")]
        public string ImageUrl { get; set; }

        // Data dodania książki do biblioteki
        [Display(Name = "Data dodania")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Stany magazynowe książki
        [Display(Name = "Liczba egzemplarzy")]
        [Range(0, int.MaxValue, ErrorMessage = "Liczba egzemplarzy nie może być ujemna")]
        public int TotalCopies { get; set; }

        [Display(Name = "Dostępne egzemplarze")]
        [Range(0, int.MaxValue, ErrorMessage = "Liczba dostępnych egzemplarzy nie może być ujemna")]
        public int AvailableCopies { get; set; }

        // Gatunki książki
        [Display(Name = "Gatunki")]
        public virtual ICollection<Genre> Genres { get; set; } = new List<Genre>();
    }
}