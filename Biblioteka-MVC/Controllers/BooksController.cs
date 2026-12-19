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
    public class BooksController : Controller
    {
        private LibraryDatabaseContext db = new LibraryDatabaseContext();

        private void PopulateGenres(IEnumerable<int> selectedGenreIds = null)
        {
            ViewBag.AllGenres = db.Genres.OrderBy(g => g.Name).ToList();
            ViewBag.SelectedGenreIds = new HashSet<int>(selectedGenreIds ?? Enumerable.Empty<int>());
        }

        private void PopulateAuthors(IEnumerable<int> selectedAuthorIds = null)
        {
            ViewBag.AllAuthors = db.Authors.OrderBy(a => a.Surname).ThenBy(a => a.Name).ToList();
            ViewBag.SelectedAuthorIds = new HashSet<int>(selectedAuthorIds ?? Enumerable.Empty<int>());
        }

        // GET: Books
        public ActionResult Index()
        {
            return View(db.Books.Include(b => b.Genres).Include(b => b.Authors).ToList());
        }

        // GET: Books/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Book book = db.Books.Include(b => b.Genres).Include(b => b.Authors).FirstOrDefault(b => b.Id == id);
            if (book == null)
            {
                return HttpNotFound();
            }
            return View(book);
        }

        // GET: Books/Create
        public ActionResult Create()
        {
            PopulateGenres();
            PopulateAuthors();
            return View();
        }

        // POST: Books/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,Title,PublishingDate,ISBN,ImageUrl")] Book book, int[] selectedGenreIds, int[] selectedAuthorIds)
        {
            if (ModelState.IsValid)
            {
                if (selectedGenreIds != null && selectedGenreIds.Length > 0)
                {
                    var selectedGenres = db.Genres
                        .Where(g => selectedGenreIds.Contains(g.Id))
                        .ToList();
                    foreach (var genre in selectedGenres)
                    {
                        book.Genres.Add(genre);
                    }
                }

                if (selectedAuthorIds != null && selectedAuthorIds.Length > 0)
                {
                    var selectedAuthors = db.Authors
                        .Where(a => selectedAuthorIds.Contains(a.Id))
                        .ToList();
                    foreach (var author in selectedAuthors)
                    {
                        book.Authors.Add(author);
                    }
                }

                db.Books.Add(book);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            PopulateGenres(selectedGenreIds);
            PopulateAuthors(selectedAuthorIds);
            return View(book);
        }

        // GET: Books/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Book book = db.Books.Include(b => b.Genres).Include(b => b.Authors).FirstOrDefault(b => b.Id == id);
            if (book == null)
            {
                return HttpNotFound();
            }
            PopulateGenres(book.Genres.Select(g => g.Id));
            PopulateAuthors(book.Authors.Select(a => a.Id));
            return View(book);
        }

        // POST: Books/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Title,PublishingDate,ISBN,ImageUrl")] Book book, int[] selectedGenreIds, int[] selectedAuthorIds)
        {
            if (ModelState.IsValid)
            {
                var existingBook = db.Books.Include(b => b.Genres).Include(b => b.Authors).FirstOrDefault(b => b.Id == book.Id);
                if (existingBook == null)
                {
                    return HttpNotFound();
                }

                existingBook.Title = book.Title;
                existingBook.PublishingDate = book.PublishingDate;
                existingBook.ISBN = book.ISBN;
                existingBook.ImageUrl = book.ImageUrl;

                existingBook.Genres.Clear();
                if (selectedGenreIds != null && selectedGenreIds.Length > 0)
                {
                    var selectedGenres = db.Genres
                        .Where(g => selectedGenreIds.Contains(g.Id))
                        .ToList();
                    foreach (var genre in selectedGenres)
                    {
                        existingBook.Genres.Add(genre);
                    }
                }

                existingBook.Authors.Clear();
                if (selectedAuthorIds != null && selectedAuthorIds.Length > 0)
                {
                    var selectedAuthors = db.Authors
                        .Where(a => selectedAuthorIds.Contains(a.Id))
                        .ToList();
                    foreach (var author in selectedAuthors)
                    {
                        existingBook.Authors.Add(author);
                    }
                }

                db.SaveChanges();
                return RedirectToAction("Index");
            }

            PopulateGenres(selectedGenreIds);
            PopulateAuthors(selectedAuthorIds);
            return View(book);
        }

        // GET: Books/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Book book = db.Books.Include(b => b.Genres).Include(b => b.Authors).FirstOrDefault(b => b.Id == id);
            if (book == null)
            {
                return HttpNotFound();
            }
            return View(book);
        }

        // POST: Books/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Book book = db.Books.Find(id);
            db.Books.Remove(book);
            db.SaveChanges();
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
