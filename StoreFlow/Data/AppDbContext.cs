using Microsoft.EntityFrameworkCore;
using StoreFlow.Models;

namespace StoreFlow.Data
{
    public class AppDbContext : DbContext
    {
        // Constructor - Accepts DbContextOptions and passes it to the base class constructor using Dependency Injection
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }



        // Represents the Products table in database
        public DbSet<Category> Categories { get; set; }

        // Represents the Categories table in database
        public DbSet<Product> Products { get; set; }
    }
}
