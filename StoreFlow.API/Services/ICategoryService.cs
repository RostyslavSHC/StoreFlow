using StoreFlow.API.Models;

namespace StoreFlow.API.Services
{
    // Interface that defines what operations the CategoryService must have
    public interface ICategoryService
    {
        Task<List<Category>> GetAllAsync(); // Get all categories
        Task<Category?> GetByIdAsync(int id); // Get a specific category by its ID
        Task<Category> CreateAsync(Category category); // Create a new category
        Task<bool> UpdateAsync(Category category); // Update an existing category
        Task<bool> DeleteAsync(int id); // Delete a category by its ID
    }
}
