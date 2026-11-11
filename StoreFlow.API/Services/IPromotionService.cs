using StoreFlow.API.Models;

namespace StoreFlow.API.Services
{
    public interface IPromotionService
    {
        // Interface that defines what operations the PromotionService must have
        Task<Promotion?> GetByCodeAsync(string code); // Get a promotion by its code, returns null if not found
    }
}
