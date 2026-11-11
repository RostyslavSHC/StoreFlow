// Interfaces tells what class must do, without specifying how it does it
using StoreFlow.API.Models;

namespace StoreFlow.API.Services
{
    // Interface that defines what operations the ProductService must have
    public interface IProductService
    {
        // Task - Asynchronous operation
        // ? - Returns a value, or null if none exists

        Task<List<Product>> GetAllAsync(); // Get all products from the database
        Task<Product?> GetByIdAsync(int id); // Get a specific product by its ID
        Task<Product> CreateAsync(Product product); // Create a new product
        Task<bool> UpdateAsync(Product product); // Update an existing product, returns true if successful
        Task<bool> DeleteAsync(int id); // Delete a product by its ID, returns true if successful

    }
}
