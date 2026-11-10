using Microsoft.EntityFrameworkCore;
using StoreFlow.API.Data;
using StoreFlow.API.Models;

namespace StoreFlow.API.Services
{
    public class PromotionService : IPromotionService
    {
        private readonly AppDbContext _context;

        public PromotionService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Promotion?> GetByCodeAsync(string code)
        {
            code = code.Trim().ToUpper();

            return await _context.Promotions
                .FirstOrDefaultAsync(p => p.Code == code && p.IsActive);
        }
    }
}
