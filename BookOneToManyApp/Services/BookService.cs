using BookOneToManyApp.Data;
using BookOneToManyApp.Models;

namespace BookOneToManyApp.Services
{
    public class BookService
    {
        private readonly ApplicationDbContext _context;
        public BookService(ApplicationDbContext context)
        {
            _context = context;
        }
        public List<BookListModel> GetBooks()
        {
            List<BookListModel> books = _context.Books
                .Select(b => new BookListModel
                {
                    Id = b.Id,
                    Title = b.Title,
                    Description = b.Description,
                    AuthorName = b.Author.Name,
                    PublishedDate = b.PublishedDate.Date,
                    Price = b.Price
                }).ToList();
            return books;

        }
    }
}