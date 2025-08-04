using BookManyEnitiesApp.Models;
using BookManyEnitiesApp.Services;
using Microsoft.AspNetCore.Mvc;
namespace BookManyEnitiesApp.Controllers
{
    public class AuthorController : Controller
    {
        private readonly Services.AuthorService _authorService;

        public AuthorController(Services.AuthorService authorService)
        {
            _authorService = authorService;
        }

        public IActionResult Index()
        {
            var authors = _authorService.GetAll();
            return View(authors);
        }

        public IActionResult Create()
        {
            var author = new Models.AuthorViewModel();
            return View(author);
        }

        [HttpPost]
        public IActionResult Create(Models.AuthorViewModel author)
        {
            if (ModelState.IsValid)
            {
                var authorResponse = new Models.AuthorViewModel
                {
                    Name = author.Name,
                    DOB = author.DOB,
                    ContactInfo = author.ContactInfo,
                    Notes = author.Notes
                };
                _authorService.Add(authorResponse); 
                return RedirectToAction("Index");
            }
            return View(author);
        }

        public IActionResult Edit(int id)
        {
            var author = _authorService.GetById(id);
            if (author == null)
            {
                return NotFound();
            }
            return View(author);
        }
        [HttpPost]
        public IActionResult Edit(int id, Models.AuthorViewModel author)
        {
            if (ModelState.IsValid)
            {
                var authorResponse = new Models.AuthorViewModel
                {
                    Id = id,
                    Name = author.Name,
                    DOB = author.DOB,
                    ContactInfo = author.ContactInfo,
                    Notes = author.Notes
                };
                bool isUpdated = _authorService.Edit(id, authorResponse);
                if (isUpdated)
                {
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError("", "Author not found.");
            }
            return View(author);
        }
        
        public IActionResult Delete(int id)
        {
            var author = _authorService.GetById(id);
            if (author == null) return NotFound();

            return View(author);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmPost(int id)
        {
            _authorService.Delete(id);
            return RedirectToAction("Index");
        }

    }
}
