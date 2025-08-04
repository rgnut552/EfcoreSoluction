using Microsoft.EntityFrameworkCore;
using EfCore1stApp.Enetites;

namespace EfCore1stApp.Data
{
    // Ensure AppDbContext inherits from Microsoft.EntityFrameworkCore.DbContext
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Define DbSet properties for your entities
        public DbSet<Student> Students { get; set; }
    // Ensure AppDbContext inherits from Microsoft.EntityFrameworkCore.DbContext
public DbSet<EfCore1stApp.Enetites.Student> Student { get; set; } = default!;
    }

    // Example entity class
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
