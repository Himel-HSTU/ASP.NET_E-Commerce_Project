using Microsoft.EntityFrameworkCore;
using E_Commerce.Models;

namespace E_Commerce.DataAccess.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Electronics", DisplayOrder = 1 },
                new Category { Id = 2, Name = "Clothing", DisplayOrder = 2 },
                new Category { Id = 3, Name = "Books", DisplayOrder = 3 },
                new Category { Id = 4, Name = "Home & Kitchen", DisplayOrder = 4 }
            );
            modelBuilder.Entity<Product>().HasData(
             new Product
             {
                 Id = 1,
                 Title = "Clean Code",
                 Description = "A handbook of agile software craftsmanship, focused on writing readable and maintainable code.",
                 ISBN = "9780132350884",
                 Author = "Robert C. Martin",
                 ListPrice = 45,
                 Price = 40,
                 Price50 = 35,
                 Price100 = 30
             },
             new Product
             {
                 Id = 2,
                 Title = "The Pragmatic Programmer",
                 Description = "Practical tips and techniques for becoming a more effective and adaptable software developer.",
                 ISBN = "9780135957059",
                 Author = "David Thomas, Andrew Hunt",
                 ListPrice = 50,
                 Price = 45,
                 Price50 = 40,
                 Price100 = 35
             },
             new Product
             {
                 Id = 3,
                 Title = "Design Patterns",
                 Description = "Elements of reusable object-oriented software, introducing the classic Gang of Four design patterns.",
                 ISBN = "9780201633610",
                 Author = "Erich Gamma, Richard Helm, Ralph Johnson, John Vlissides",
                 ListPrice = 55,
                 Price = 50,
                 Price50 = 45,
                 Price100 = 40
             },
             new Product
             {
                 Id = 4,
                 Title = "You Don't Know JS",
                 Description = "A deep dive into JavaScript's core mechanisms, covering scope, closures, and asynchronous programming.",
                 ISBN = "9781491924464",
                 Author = "Kyle Simpson",
                 ListPrice = 30,
                 Price = 27,
                 Price50 = 24,
                 Price100 = 20
             },
             new Product
             {
                 Id = 5,
                 Title = "Database System Concepts",
                 Description = "A comprehensive introduction to database systems, covering design, implementation, and management.",
                 ISBN = "9780078022159",
                 Author = "Abraham Silberschatz, Henry Korth, S. Sudarshan",
                 ListPrice = 65,
                 Price = 60,
                 Price50 = 55,
                 Price100 = 48
             }
 );

        }
    }
}
