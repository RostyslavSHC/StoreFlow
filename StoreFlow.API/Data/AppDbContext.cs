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

        public DbSet<Category> Categories { get; set; } // Represents Category table in database

        public DbSet<Product> Products { get; set; } // Represents Products table in database

        public DbSet<Sale> Sales { get; set; } // Represents Sales table in database
        public DbSet<SaleItem> SaleItems { get; set; } // Represents SaleItems table in database
        public DbSet<Employee> Employees { get; set; } // Represents Employees table in database
        public DbSet<Promotion> Promotions { get; set; }
    }
}
