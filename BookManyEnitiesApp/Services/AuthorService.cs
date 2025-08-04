using BookManyEnitiesApp.Data;
using BookManyEnitiesApp.Enities;
using BookManyEnitiesApp.Models;

namespace BookManyEnitiesApp.Services
{
    public class AuthorService
    {
        private readonly ApplicationDbContext _context;
        public AuthorService(ApplicationDbContext context)
        {
            _context = context;
        }
        public List<AuthorViewModel> GetAll()
        {
            List<AuthorViewModel> authorResponseModels = new List<AuthorViewModel>();
            List<Author> entites = _context.Authors.ToList();
            entites.ForEach(author =>
            {
                AuthorViewModel authorResponseModel = new AuthorViewModel
                {
                    Id = author.Id,
                    Name = author.Name,
                    ContactInfo = author.ContactInfo,
                    DOB = author.DOB,
                    Notes = author.Notes
                };
                authorResponseModels.Add(authorResponseModel);
            });
            return authorResponseModels;
        }
        public AuthorViewModel GetById(int id)
        {
            var author = _context.Authors.FirstOrDefault(a => a.Id == id);
            if (author == null)
            {
                return null;
            }

            return new AuthorViewModel
            {
                Id = author.Id,
                Name = author.Name,
                DOB = author.DOB,
                ContactInfo = author.ContactInfo,
                Notes = author.Notes
            };

        }

        public bool Edit(int id, AuthorViewModel model)
        {
            var author = _context.Authors.FirstOrDefault(a => a.Id == id);
            if (author == null)
            {
                return false;
            }

            author.Name = model.Name;
            author.DOB = model.DOB;
            author.ContactInfo = model.ContactInfo;
            author.Notes = model.Notes;

            _context.SaveChanges();
            return true;
        }

        public bool Delete(int id)
        {
            var author = _context.Authors.FirstOrDefault(a => a.Id == id);
            if (author == null)
            {
                return false;
            }

            _context.Authors.Remove(author);
            _context.SaveChanges();
            return true;
        }

        public int Add(AuthorViewModel model)
        {
            var author = new Author
            {
                Name = model.Name,
                DOB = model.DOB,
                ContactInfo = model.ContactInfo,
                Notes = model.Notes
            };

            _context.Authors.Add(author);
            _context.SaveChanges();
            return author.Id;
        }
    }
}
