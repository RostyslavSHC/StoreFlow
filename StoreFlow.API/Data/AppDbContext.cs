using StoreFlow.API.Entities;
using System.Linq;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace StoreFlow.API.Data
{
    public class AppDbContext : IdentityDbContext<IdentityUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        #region DbSets
        public DbSet<CategoryEntity> Categories => Set<CategoryEntity>();
        public DbSet<SubCategoryEntity> SubCategories => Set<SubCategoryEntity>();
        public DbSet<ProductEntity> Products => Set<ProductEntity>();
        public DbSet<CustomerEntity> Customers => Set<CustomerEntity>();
        public DbSet<InventoryEntity> Inventory => Set<InventoryEntity>();
        public DbSet<ShoppingCartEntity> ShoppingCarts => Set<ShoppingCartEntity>();
        public DbSet<ShoppingCartItemEntity> ShoppingCartItems => Set<ShoppingCartItemEntity>();
        public DbSet<DealEntity> Deals => Set<DealEntity>();
        public DbSet<CouponEntity> Coupons => Set<CouponEntity>();
        public DbSet<OrderEntity> Orders => Set<OrderEntity>();
        public DbSet<OrderItemEntity> OrderItems => Set<OrderItemEntity>();
        #endregion
    
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Set universal decimal(18,2) precision across all entities
            foreach (var property in modelBuilder.Model.GetEntityTypes()
                .SelectMany(t => t.GetProperties())
                .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?)))
            {
                property.SetColumnType("decimal(18,2)");
            }
        }
    }
}

