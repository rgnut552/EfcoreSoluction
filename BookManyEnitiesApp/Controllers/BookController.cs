using BookManyEnitiesApp.Models;
using BookManyEnitiesApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookManyEnitiesApp.Controllers
{
    public class BookController : Controller
    {
        private readonly Services.BookService _bookService;
        public BookController(Services.BookService bookService)
        {
            _bookService = bookService;
        }
        public IActionResult Index()
        {
            List<Models.BookResponseModel> books = _bookService.GetAll();
            return View(books);
        }
        public IActionResult Create()
        {
            Models.BookResponseModel book = new Models.BookResponseModel();
            return View(book);
        }
        [HttpPost]
        public IActionResult Create(Models.BookResponseModel book)
        {
            if (ModelState.IsValid)
            {
                var bookRequest = new Models.BookRequestModel
                {
                    Title = book.Title,
                    Description = book.Description,
                    AuthorId = book.AuthorId,
                    CategoryId = book.CategoryId,
                    PublishedDate = book.PublishedDate,
                    Price = book.Price
                };

                _bookService.Add(bookRequest);
                return RedirectToAction("Index");
            }
            return View(book);
        }
        public IActionResult Edit(int id)
        {
            var book = _bookService.GetById(id);
            if (book == null)
            {
                return NotFound();
            }
            return View(book);
        }
        [HttpPost]
        public IActionResult Edit(int id, Models.BookResponseModel book)
        {
            if (ModelState.IsValid)
            {
                var bookRequest = new Models.BookRequestModel
                {
                    Id = id,
                    Title = book.Title,
                    Description = book.Description,
                    AuthorId = book.AuthorId,
                    CategoryId = book.CategoryId,
                    PublishedDate = book.PublishedDate,
                    Price = book.Price
                };
                _bookService.Edit(bookRequest);
                return RedirectToAction("Index");
            }
            return View(book);
        }
        public IActionResult Delete(int id)
        {
            BookResponseModel? book = _bookService.GetById(id);
            if (book == null) return NotFound();

            return View(book);
        }
        public IActionResult Details(int id)
        {
            var book = _bookService.GetById(id);
            if (book == null)
            {
                return NotFound();
            }
            return View(book);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmPost(int id)
        {
            _bookService.Delete(id);
            return RedirectToAction("Index");
        }

    }
}
