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
                 Price100 = 30,
                 CategoryID = 3,
                 ImageUrl = "https://images-na.ssl-images-amazon.com/images/I/41xShlnTZTL._SX374_BO1,204,203,200_.jpg"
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
                 Price100 = 35,
                 CategoryID = 2,
                 ImageUrl = "https://images-na.ssl-images-amazon.com/images/I/41as+WafrFL._SX258_BO1,204,203,200_.jpg"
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
                 Price100 = 40,
                 CategoryID = 1,
                 ImageUrl = "https://images-na.ssl-images-amazon.com/images/I/51kuc0iWoUL._SX258_BO1,204,203,200_.jpg"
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
                 Price100 = 20,
                 CategoryID = 1,
                 ImageUrl = "https://images-na.ssl-images-amazon.com/images/I/51b5YG6Y1rL._SX218_BO1,204,203,200_QL40_FMwebp_.jpg"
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
                 Price100 = 48,
                 CategoryID = 4,
                 ImageUrl = "https://images-na.ssl-images-amazon.com/images/I/51Z0nLAfLmL._SX379_BO1,204,203,200_.jpg"
             }
 );

        }
    }
}
