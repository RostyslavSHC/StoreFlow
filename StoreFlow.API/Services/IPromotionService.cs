using StoreFlow.API.Models;

namespace StoreFlow.API.Services
{
    public interface IPromotionService
    {
        Task<Promotion?> GetByCodeAsync(string code);
    }
}
