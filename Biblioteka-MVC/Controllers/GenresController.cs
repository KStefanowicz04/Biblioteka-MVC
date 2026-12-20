using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Biblioteka_MVC.Models;

namespace Biblioteka_MVC.Controllers
{
    public class GenresController : Controller
    {
        private LibraryDatabaseContext db = new LibraryDatabaseContext();

        private HashSet<int> GetDescendantIds(int genreId, List<Genre> allGenres)
        {
            var descendants = new HashSet<int>();
            var queue = new Queue<int>();
            queue.Enqueue(genreId);

            while (queue.Count > 0)
            {
                var currentId = queue.Dequeue();
                foreach (var child in allGenres.Where(g => g.ParentGenreId == currentId))
                {
                    if (descendants.Add(child.Id))
                    {
                        queue.Enqueue(child.Id);
                    }
                }
            }

            return descendants;
        }

        private void PopulateParentGenres(int? selectedParentId = null, int? excludeGenreId = null)
        {
            var allGenres = db.Genres.OrderBy(g => g.Name).ToList();
            var excludedIds = new HashSet<int>();

            if (excludeGenreId.HasValue)
            {
                excludedIds.Add(excludeGenreId.Value);
                foreach (var id in GetDescendantIds(excludeGenreId.Value, allGenres))
                {
                    excludedIds.Add(id);
                }
            }

            var items = new List<SelectListItem>();
            void AddChildren(int? parentId, int level)
            {
                var children = allGenres
                    .Where(g => g.ParentGenreId == parentId && !excludedIds.Contains(g.Id))
                    .OrderBy(g => g.Name);

                foreach (var child in children)
                {
                    var prefix = level > 0 ? string.Concat(Enumerable.Repeat("— ", level)) : string.Empty;
                    items.Add(new SelectListItem
                    {
                        Value = child.Id.ToString(),
                        Text = prefix + child.Name,
                        Selected = selectedParentId.HasValue && selectedParentId.Value == child.Id
                    });
                    AddChildren(child.Id, level + 1);
                }
            }

            AddChildren(null, 0);
            ViewBag.ParentGenreId = new SelectList(items, "Value", "Text", selectedParentId?.ToString());
        }

        // GET: Genres
        public ActionResult Index()
        {
            var genres = db.Genres
                .Include(g => g.ParentGenre)
                .Include(g => g.SubGenres)
                .OrderBy(g => g.Name)
                .ToList();
            return View(genres);
        }

        // GET: Genres/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Genre genre = db.Genres
                .Include(g => g.ParentGenre)
                .Include(g => g.SubGenres)
                .Include(g => g.Books)
                .FirstOrDefault(g => g.Id == id);
            if (genre == null)
            {
                return HttpNotFound();
            }
            return View(genre);
        }

        // GET: Genres/Create
        public ActionResult Create(int? parentId)
        {
            PopulateParentGenres(parentId);
            return View(new Genre { ParentGenreId = parentId });
        }

        // POST: Genres/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,Name,ParentGenreId")] Genre genre)
        {
            if (ModelState.IsValid)
            {
                db.Genres.Add(genre);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            PopulateParentGenres(genre.ParentGenreId);
            return View(genre);
        }

        // GET: Genres/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Genre genre = db.Genres.Find(id);
            if (genre == null)
            {
                return HttpNotFound();
            }
            PopulateParentGenres(genre.ParentGenreId, genre.Id);
            return View(genre);
        }

        // POST: Genres/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Name,ParentGenreId")] Genre genre)
        {
            if (genre.ParentGenreId.HasValue)
            {
                var allGenres = db.Genres.AsNoTracking().ToList();
                var descendants = GetDescendantIds(genre.Id, allGenres);
                if (genre.ParentGenreId.Value == genre.Id || descendants.Contains(genre.ParentGenreId.Value))
                {
                    ModelState.AddModelError("ParentGenreId", "Gatunek nie może być swoim własnym gatunkiem nadrzędnym ani należeć do własnego podgatunku.");
                }
            }

            if (ModelState.IsValid)
            {
                db.Entry(genre).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            PopulateParentGenres(genre.ParentGenreId, genre.Id);
            return View(genre);
        }

        // GET: Genres/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Genre genre = db.Genres
                .Include(g => g.ParentGenre)
                .Include(g => g.SubGenres)
                .FirstOrDefault(g => g.Id == id);
            if (genre == null)
            {
                return HttpNotFound();
            }
            return View(genre);
        }

        // POST: Genres/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Genre genre = db.Genres.Include(g => g.SubGenres).FirstOrDefault(g => g.Id == id);
            if (genre != null)
            {
                // Przenieś podgatunki poziom wyżej przed usunięciem rodzica
                foreach (var subGenre in genre.SubGenres.ToList())
                {
                    subGenre.ParentGenreId = genre.ParentGenreId;
                }

                db.Genres.Remove(genre);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
