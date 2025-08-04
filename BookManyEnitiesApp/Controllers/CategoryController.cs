using BookManyEnitiesApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookManyEnitiesApp.Controllers
{
    public class CategoryController : Controller
    {
        private readonly Services.CategoryService _categoryService;
        public CategoryController(Services.CategoryService categoryService)
        {
            _categoryService = categoryService;
        }
        public IActionResult Index()
        {
            var categories = _categoryService.GetAll();
            return View(categories);
        }
        public IActionResult Create()
        {
            var category = new Models.CategoryViewModel();
            return View(category);
        }
        [HttpPost]
        public IActionResult Create(Models.CategoryViewModel category)
        {
            if (ModelState.IsValid)
            {
                var categoryResponse = new Models.CategoryViewModel
                {
                    Name = category.Name,
                    Description = category.Description
                };
                _categoryService.Add(categoryResponse);
                return RedirectToAction("Index");
            }
            return View(category);
        }
        public IActionResult Edit(int id)
        {
            var category = _categoryService.GetById(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }
        [HttpPost]
        public IActionResult Edit(int id, Models.CategoryViewModel category)
        {
            if (ModelState.IsValid)
            {
                var categoryResponse = new Models.CategoryViewModel
                {
                    Id = id,
                    Name = category.Name,
                    Description = category.Description
                };
               bool isUpdated = _categoryService.Edit(id, categoryResponse);
                if (isUpdated) {
                   return RedirectToAction("Index");
                }
                ModelState.AddModelError("", "Failed to update category. Please try again.");
                return View(category);
            }
            return View(category);
        }
        public IActionResult Delete(int id)
        {
            var author = _categoryService.GetById(id);
            if (author == null) return NotFound();

            return View(author);
        }
        public IActionResult Details(int id)
        {
            var category = _categoryService.GetById(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmPost(int id)
        {
            _categoryService.Delete(id);
            return RedirectToAction("Index");
        }

    }
}
