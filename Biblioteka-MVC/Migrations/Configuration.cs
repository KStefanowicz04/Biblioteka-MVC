namespace Biblioteka_MVC.Migrations
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<Biblioteka_MVC.Models.LibraryDatabaseContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = true;
        }

        protected override void Seed(Biblioteka_MVC.Models.LibraryDatabaseContext context)
        {
            context.Genres.AddOrUpdate(
                g => g.Name,
                new Biblioteka_MVC.Models.Genre { Name = "Fantastyka" },
                new Biblioteka_MVC.Models.Genre { Name = "Science Fiction" },
                new Biblioteka_MVC.Models.Genre { Name = "Kryminał" },
                new Biblioteka_MVC.Models.Genre { Name = "Thriller" },
                new Biblioteka_MVC.Models.Genre { Name = "Horror" },
                new Biblioteka_MVC.Models.Genre { Name = "Romans" },
                new Biblioteka_MVC.Models.Genre { Name = "Literatura obyczajowa" },
                new Biblioteka_MVC.Models.Genre { Name = "Literatura piękna" },
                new Biblioteka_MVC.Models.Genre { Name = "Powieść historyczna" },
                new Biblioteka_MVC.Models.Genre { Name = "Przygodowa" },
                new Biblioteka_MVC.Models.Genre { Name = "Biografia i autobiografia" },
                new Biblioteka_MVC.Models.Genre { Name = "Reportaż" },
                new Biblioteka_MVC.Models.Genre { Name = "Literatura faktu" },
                new Biblioteka_MVC.Models.Genre { Name = "Poradnik" },
                new Biblioteka_MVC.Models.Genre { Name = "Literatura młodzieżowa" },
                new Biblioteka_MVC.Models.Genre { Name = "Literatura dziecięca" },
                new Biblioteka_MVC.Models.Genre { Name = "Klasyka" },
                new Biblioteka_MVC.Models.Genre { Name = "Poezja" }
            );
            context.SaveChanges();
        }
    }
}
