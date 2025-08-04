using Microsoft.EntityFrameworkCore;
using BookOneToManyApp.Models;
using BookOneToManyApp.Enities;
namespace BookOneToManyApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Enities.Book> Books { get; set; } = null!;
        public DbSet<Enities.Author> Authors { get; set; } = null!;
        public DbSet<Enities.Category> Categories { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>()
                 .HasOne(b => b.Author)
                 .WithMany(a => a.Books)
                 .HasForeignKey(b => b.AuthorId);
        }
    }
}
