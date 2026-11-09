using Microsoft.EntityFrameworkCore;
using StoreFlow.API.Data;
using StoreFlow.API.Models;

namespace StoreFlow.API.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _context;

        public CategoryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Category>> GetAllAsync()
        {
            return await _context.Categories.ToListAsync();
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == id);
        }









        public async Task<Category> CreateAsync(Category category)
        {
            // Remove unnecessary spaces
            category.Name = category.Name.Trim();

            // Check if category name already exists
            bool categoryExists = await _context.Categories
                .AnyAsync(c => c.Name == category.Name);

            if (categoryExists)
            {
                throw new InvalidOperationException("This category already exists.");
            }

            // Save category to database
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return category;
        }




        public async Task<bool> UpdateAsync(Category category)
        {
            // Find the existing category
            var existingCategory = await _context.Categories
                .FindAsync(category.Id);

            if (existingCategory == null)
            {
                return false;
            }

            // Remove unnecessary spaces
            category.Name = category.Name.Trim();

            // Check if another category already has this name
            bool categoryExists = await _context.Categories
                .AnyAsync(c => c.Name == category.Name && c.Id != category.Id);

            if (categoryExists)
            {
                throw new InvalidOperationException("This category already exists.");
            }

            // Update category name
            existingCategory.Name = category.Name;

            await _context.SaveChangesAsync();

            return true;
        }







        public async Task<bool> DeleteAsync(int id)
        {
            // Find the category
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
            {
                return false;
            }

            // Check if this category contains products
            bool hasProducts = await _context.Products
                .AnyAsync(p => p.CategoryId == id);

            if (hasProducts)
            {
                throw new InvalidOperationException(
                    "Cannot delete a category that contains products.");
            }

            // Remove category from database
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            return true;
        }





    }
}
