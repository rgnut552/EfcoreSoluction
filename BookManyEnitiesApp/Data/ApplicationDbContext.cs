using Microsoft.EntityFrameworkCore;
using BookManyEnitiesApp.Models;
namespace BookManyEnitiesApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Enities.Book> Books { get; set; } = null!;
        public DbSet<Enities.Author> Authors { get; set; } = null!;
        public DbSet<Enities.Category> Categories { get; set; } = null!;
        public DbSet<BookManyEnitiesApp.Models.AuthorViewModel> AuthorResponseModel { get; set; } = default!;
        public DbSet<BookManyEnitiesApp.Models.CategoryViewModel> CategoryResponseModel { get; set; } = default!;
        public DbSet<BookManyEnitiesApp.Models.BookResponseModel> BookResponseModel { get; set; } = default!;
        public DbSet<BookManyEnitiesApp.Models.BookRequestModel> BookRequestModel { get; set; } = default!;
    }
}
