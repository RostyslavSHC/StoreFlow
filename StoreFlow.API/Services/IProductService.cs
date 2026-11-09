// Interfaces tells what class must do, without specifying how it does it
using StoreFlow.API.Models;

namespace StoreFlow.API.Services
{
    public interface IProductService
    {
        // Task - Asynchronous operation
        // ? - Returns a value, or null if none exists

        Task<List<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task<Product> CreateAsync(Product product);
        Task<bool> UpdateAsync(Product product);
        Task<bool> DeleteAsync(int id);

    }
}
