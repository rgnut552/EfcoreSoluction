using BookManyEnitiesApp.Data;
using BookManyEnitiesApp.Enities;
using BookManyEnitiesApp.Models;

namespace BookManyEnitiesApp.Services
{
    public class CategoryService
    {
        private readonly ApplicationDbContext _context;
        public CategoryService(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<CategoryViewModel> GetAll()
        {
            List<CategoryViewModel> categoryResponseModels = new List<CategoryViewModel>();
            List<Category> entites = _context.Categories.ToList();
            entites.ForEach(cate =>
            {
                CategoryViewModel categoryResponseModel = new CategoryViewModel
                {
                    Id = cate.Id,
                    Name = cate.Name,
                    Description = cate.Description
                };
                categoryResponseModels.Add(categoryResponseModel);
            });
            return categoryResponseModels;
        }

        public CategoryViewModel? GetById(int id)
        {
            var entity = _context.Categories.FirstOrDefault(c => c.Id == id);
            if (entity == null)
                return null;

            var model = new CategoryViewModel
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description
            };
            return model;
        }

        public int Add(CategoryViewModel model)
        {
            var entity = new Category
            {
                Name = model.Name,
                Description = model.Description
            };
            _context.Categories.Add(entity);
            _context.SaveChanges();
            return entity.Id;
        }

        public bool Edit(int id, CategoryViewModel model)
        {
            var entity = _context.Categories.FirstOrDefault(c => c.Id == id);
            if (entity == null)
                return false;

            entity.Name = model.Name;
            entity.Description = model.Description;
            _context.SaveChanges();
            return true;
        }

        public bool Delete(int id)
        {
            var entity = _context.Categories.FirstOrDefault(c => c.Id == id);
            if (entity == null)
                return false;

            _context.Categories.Remove(entity);
            _context.SaveChanges();
            return true;
        }
    }
}
