using BookManyEnitiesApp.Data;
using BookManyEnitiesApp.Enities;
using BookManyEnitiesApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;


namespace BookManyEnitiesApp.Services
{
    public class BookService
    {
        private readonly ApplicationDbContext _context;
        public BookService(ApplicationDbContext context)
        {
            _context = context;
        }
        public List<BookResponseModel> GetAll()
        {
            List<BookResponseModel> bookResponseModels = new List<BookResponseModel>();
            List<Book> entities = _context.Books.ToList();
            entities.ForEach(book =>
            {
                BookResponseModel bookResponseModel = new BookResponseModel
                {
                    Id = book.Id,
                    Title = book.Title,
                    Description = book.Description,
                    AuthorName = _context.Authors.FirstOrDefault(a => a.Id.ToString() == book.AuthorId)?.Name ?? string.Empty,
                    CategoryName = _context.Categories.FirstOrDefault(c => c.Id == book.CategoryId)?.Name ?? string.Empty,
                    PublishedDate = book.PublishedDate,
                    Price = book.Price
                };
                bookResponseModels.Add(bookResponseModel);
            });
            return bookResponseModels;
        }
        public BookResponseModel? GetById(int id)
        {
            var book = _context.Books.FirstOrDefault(b => b.Id == id);
            if (book == null)
            {
                return null;
            }

            var authorName = _context.Authors.FirstOrDefault(a => a.Id.ToString() == book.AuthorId)?.Name ?? string.Empty;
            var categoryName = _context.Categories.FirstOrDefault(c => c.Id == book.CategoryId)?.Name ?? string.Empty;

            return new BookResponseModel
            {
                Id = book.Id,
                Title = book.Title,
                Description = book.Description,
                AuthorId = book.AuthorId,
                AuthorName = authorName,
                CategoryId = book.CategoryId,
                CategoryName = categoryName,
                PublishedDate = book.PublishedDate,
                Price = book.Price
            };
        }
        public void Add(BookRequestModel Model)
        {
            Book book = new Book
            {
                Title = Model.Title,
                Description = Model.Description ?? string.Empty, 
                AuthorId = Model.AuthorId,
                CategoryId = Model.CategoryId,
                PublishedDate = Model.PublishedDate ?? DateTime.MinValue,
                Price = Model.Price
            };
            _context.Books.Add(book);
            _context.SaveChanges();
        }
        [HttpGet]
        public void Edit(BookRequestModel Model)
        {
            var book = _context.Books.FirstOrDefault(b => b.Id == Model.Id);
            if (book != null)
            {
                book.Title = Model.Title;
                book.Description = Model.Description ?? string.Empty; 
                book.AuthorId = Model.AuthorId;
                book.CategoryId = Model.CategoryId;
                book.PublishedDate = Model.PublishedDate ?? DateTime.MinValue;
                book.Price = Model.Price;
                _context.Books.Update(book);
                _context.SaveChanges();
            }
            else
            {
                throw new KeyNotFoundException($"Book with ID {Model.Id} not found.");
            }
        }
        public void Delete(int id)
        {
            var book = _context.Books.FirstOrDefault(b => b.Id == id);
            if (book != null)
            {
                _context.Books.Remove(book);
                _context.SaveChanges();
            }
            else
            {
                throw new KeyNotFoundException($"Book with ID {id} not found.");
            }
        }
    }
}
