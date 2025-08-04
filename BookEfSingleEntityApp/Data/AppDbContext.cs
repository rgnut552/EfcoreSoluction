using BookEfSingleEntityApp.Enetites;
using Microsoft.EntityFrameworkCore;
namespace BookEfSingleEntityApp.Data

{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
        public DbSet<Book> Books { get; set; } = default!;
    }
}
