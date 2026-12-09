using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StoreFlow.API.Mappings;
using Microsoft.EntityFrameworkCore;
using StoreFlow.API.Data;
using StoreFlow.API.Entities;
using StoreFlow.API.Exceptions;
using StoreFlow.Library.Shared.DTOs;
using StoreFlow.Library.Shared.Interfaces;

namespace StoreFlow.API.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;

        public ProductService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProductDto>> GetAllAsync()
        {
            var items = await _context.Products
                .Include(x => x.Category)
                .Include(x => x.SubCategory)
                .AsNoTracking()
                .ToListAsync();
            return items.Select(x =>
            {
                var dto = x.ToDto();
                dto.CategoryName = x.Category?.Name ?? string.Empty;
                dto.SubCategoryName = x.SubCategory?.Name ?? string.Empty;
                return dto;
            }).ToList();
        }

        public async Task<ProductDto?> GetByIdAsync(int productId)
        {
            var entity = await _context.Products
                .Include(x => x.Category)
                .Include(x => x.SubCategory)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.ProductId == productId);
            if (entity == null) throw new NotFoundException(nameof(ProductEntity), productId);
            var dto = entity.ToDto();
            dto.CategoryName = entity.Category?.Name ?? string.Empty;
            dto.SubCategoryName = entity.SubCategory?.Name ?? string.Empty;
            return dto;
        }

        public async Task<ProductDto> CreateAsync(CreateProductDto dto)
        {
            var entity = dto.ToEntity();
            _context.Products.Add(entity);
            await _context.SaveChangesAsync();
            return entity.ToDto();
        }

        public async Task<ProductDto> UpdateAsync(int productId, UpdateProductDto dto)
        {
            var entity = await _context.Products.FindAsync(productId);
            if (entity == null) throw new NotFoundException(nameof(ProductEntity), productId);
            dto.ApplyTo(entity);
            await _context.SaveChangesAsync();
            return entity.ToDto();
        }

        public async Task DeleteAsync(int productId)
        {
            var entity = await _context.Products.FindAsync(productId);
            if (entity == null) throw new NotFoundException(nameof(ProductEntity), productId);
            _context.Products.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}

