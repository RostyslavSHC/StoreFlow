using StoreFlow.API.Models;

namespace StoreFlow.API.Services
{
    public interface ISaleService
    {
        // Interface that defines what operations the SaleService must have
        Task<List<Sale>> GetAllAsync(); // Get all sales from database
        Task<Sale?> GetByIdAsync(int id); // Get sale by its Id. Returns null if sale doesn't exist
        Task<Sale> CreateAsync(CheckoutRequest sale); // Create new sale. Save transaction and update product stock
    }
}
