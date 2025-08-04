using BookEfSingleEntityApp.Data;
using BookEfSingleEntityApp.Enetites;
using Microsoft.AspNetCore.Mvc;

namespace BookEfSingleEntityApp.Controllers
{
    public class BookController : Controller
    {
            private readonly AppDbContext _context;
            public BookController(AppDbContext context)
            {
                _context = context;
            }

            public IActionResult Index()
            {
                List<Book> books = _context.Books
                    .Select(b => new Book
                    {
                        Id = b.Id,
                        Title = b.Title,
                        Author = b.Author,
                        Publisher = b.Publisher,
                        YearPublished = b.YearPublished,
                        Price = b.Price
                    })
                    .ToList();
                return View(books);
            }

            [HttpGet]
            public IActionResult Create()
            {
                Book book = new Book();
                return View(book);
            }

            [HttpPost]
            public IActionResult Create(Book book)
            {
                if (ModelState.IsValid)
                {
                    _context.Books.Add(book);
                    _context.SaveChanges();
                    return RedirectToAction("Index");
                }
                return View("Index");
            }
            [HttpGet]
            public IActionResult Edit(int id)
            {
                var dbBook = _context.Books.Find(id);
                if (dbBook == null)
                {
                    return NotFound();
                }

                Book book = new Book
                {
                    Id = dbBook.Id,
                    Title = dbBook.Title,
                    Author = dbBook.Author,
                    Publisher = dbBook.Publisher,
                    YearPublished = dbBook.YearPublished,
                    Price = dbBook.Price
                };

                return View(book);
            }

            [HttpPost]
            public IActionResult Edit(Book book)
            {
                if (ModelState.IsValid)
                {
                    var dbBook = _context.Books.Find(book.Id);
                    if (dbBook == null)
                    {
                        return NotFound();
                    }
                    dbBook.Title = book.Title;
                    dbBook.Author = book.Author;
                    dbBook.Publisher = book.Publisher;
                    dbBook.YearPublished = book.YearPublished;
                    dbBook.Price = book.Price;

                    _context.SaveChanges();
                    return RedirectToAction("Index");
                }
                return View(book);
            }
            public IActionResult Delete(int id)
            {
                var book = _context.Books.Find(id);
                if (book == null)
                {
                    return NotFound();
                }

                _context.Books.Remove(book);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            [HttpGet]
            public IActionResult Details(int id)
            {
                var book = _context.Books.Find(id);
                if (book == null)
                {
                    return NotFound();
                }
                Book bookDetails = new Book
                {
                    Id = book.Id,
                    Title = book.Title,
                    Author = book.Author,
                    Publisher = book.Publisher,
                    YearPublished = book.YearPublished,
                    Price = book.Price
                };
                return View(bookDetails);
            }
        
    }
}
