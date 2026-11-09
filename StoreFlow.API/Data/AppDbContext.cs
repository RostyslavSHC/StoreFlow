using Microsoft.EntityFrameworkCore;
using StoreFlow.API.Models;

namespace StoreFlow.API.Data
{
    public class AppDbContext : DbContext
    {
        // Constructor - Accepts DbContextOptions and passes it to the base class constructor using Dependency Injection
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }



        // Represents the Category table in database
        public DbSet<Category> Categories { get; set; }

        // Represents the Products table in database
        public DbSet<Product> Products { get; set; }
    }
}
