using BooksMVC_MIST450sec01.Data;
using BooksMVC_MIST450sec01.Models;
using Microsoft.AspNetCore.Mvc;

namespace BooksMVC_MIST450sec01.Controllers
{
    public class BookController : Controller
    {

        private BooksDbContext _context; //persist throughout the class
        public BookController(BooksDbContext context) //dependency injection
        {
            _context = context;


        }


        public IActionResult Index(string? searchTerm, string? authorName, decimal? minPrice, decimal? maxPrice, DateTime? publishedAfter, DateTime? publishedBefore)
        {
            //var bookList = _context.Books.ToList(); //fetches a list of books from the database

            //return View(bookList); //passes the list of books to the view

            var books = _context.Books.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                books = books = books.Where(b => b.Name.Contains(searchTerm) || b.Description.Contains(searchTerm));
            }

            if (!string.IsNullOrWhiteSpace(authorName))
            {
                books = books = books.Where(b => b.Author.Contains(authorName));
            }

            if ((minPrice.HasValue))
            {
                books = books.Where(b => b.Price >= minPrice);
            }

            if ((maxPrice.HasValue))
            {
                books = books.Where(b => b.Price <= maxPrice);
            }

            if (publishedAfter.HasValue)
            {
                books = books.Where(b => b.DatePublished >= publishedAfter);
            }

            if (publishedBefore.HasValue)
            {
                books = books.Where(b => b.DatePublished <= publishedBefore);
            }
            //keep user input values in the search form after the search is performed

            ViewData["SearchTerm"] = searchTerm;
            ViewData["AuthorName"] = authorName;
            ViewData["MinPrice"] = minPrice;
            ViewData["MaxPrice"] = maxPrice;
            ViewData["PublishedAfterSearch"] = publishedAfter?.ToString("yyyy-MM-dd");
            ViewData["PublishedBeforeSearch"] = publishedBefore?.ToString("yyyy-MM-dd");

            return View(books.ToList());
        }

        [HttpGet]
        public IActionResult Create()//create a new book record
        {

            return View();//reurns a blank form to the user

        }

        [HttpPost]
        public IActionResult Create(Book bookObj)
        {
            _context.Books.Add(bookObj);
            _context.SaveChanges();

            return RedirectToAction("Index");

        }

        public IActionResult Details(int id)
        {
            var retrievedBook = _context.Books.Find(id);

            return View(retrievedBook);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var retrievedBook = _context.Books.Find(id);

            return View(retrievedBook);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("Book___Id,Description,Name,Author,DatePublished,Genre,Price")] Book updatedBook)
        {
            if (ModelState.IsValid)
            {
                _context.Books.Update(updatedBook);
                _context.SaveChanges();

            }
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            Book retrievedBook = _context.Books.Find(id);

            return View(retrievedBook);


        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePost(int id)
        {

            var bk = _context.Books.Find(id);

            _context.Books.Remove(bk);
            _context.SaveChanges();

            return RedirectToAction("Index");

        }

    }
}
