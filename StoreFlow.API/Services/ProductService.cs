using Microsoft.EntityFrameworkCore;
using StoreFlow.API.Data;
using StoreFlow.API.Models;

namespace StoreFlow.API.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;
        public ProductService (AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Product>> GetAllAsync()
        {
            return await _context.Products
                .Include(p => p.Category)
                .ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Product> CreateAsync(Product product)
        {
            // Remove unnecessary spaces
            product.SKU = product.SKU.Trim();
            product.Barcode = string.IsNullOrWhiteSpace(product.Barcode) ? null : product.Barcode.Trim();

            // Check if SKU already exists
            bool skuExists = await _context.Products
                .AnyAsync(p => p.SKU == product.SKU);

            if (skuExists)
            {
                throw new InvalidOperationException("This SKU already exists.");
            }
            
            // Check if Barcode already exists
            if (product.Barcode != null)
            {
                bool barcodeExists = await _context.Products
                    .AnyAsync(p => p.Barcode == product.Barcode);

                if (barcodeExists)
                {
                    throw new InvalidOperationException("This barcode already exists.");
                }
            }

            // Check if selected Category exists
            bool categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == product.CategoryId);
            
            if (!categoryExists)
            {
                throw new InvalidOperationException("Select a valid category.");
            }

            // Save product to database
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return product;


        }




        public async Task<bool> UpdateAsync(Product product)
        {
            // Find the existing product
            var existingProduct = await _context.Products
                .FindAsync(product.Id);

            if (existingProduct == null)
            {
                return false;
            }

            // Remove unnecessary spaces
            product.SKU = product.SKU.Trim();
            product.Barcode = string.IsNullOrWhiteSpace(product.Barcode) ? null : product.Barcode.Trim();

            // Check if another product alredady has this SKU
            bool skuExists = await _context.Products.AnyAsync(p => p.SKU == product.SKU && p.Id != product.Id);

            if (skuExists)
            {
                throw new InvalidOperationException("This SKU already exists.");
            }    



            // Check if another product already has this Barcode
            if (product.Barcode != null)
            {
                bool barcodeExists = await _context.Products
                    .AnyAsync(p => p.Barcode == product.Barcode && p.Id != product.Id);

                if (barcodeExists)
                {
                    throw new InvalidOperationException("This barcode already exists.");
                }
            }


            // Check if selected Category exists
            bool categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == product.CategoryId);

            if (!categoryExists)
            {
                throw new InvalidOperationException("Select a valid category.");
            }

            // Update existing product
            existingProduct.Name = product.Name;
            existingProduct.Description = product.Description;
            existingProduct.Price = product.Price;
            existingProduct.TaxRate = product.TaxRate;
            existingProduct.StockQuantity = product.StockQuantity;
            existingProduct.Notes = product.Notes;
            existingProduct.SKU = product.SKU;
            existingProduct.Barcode = product.Barcode;
            existingProduct.CategoryId = product.CategoryId;

            await _context.SaveChangesAsync();

            return true;
        }





        public async Task<bool> DeleteAsync(int id)
        {
            // Find product
            var product = await _context.Products.FindAsync(id);

            // return false if product doesn't exist
            if (product == null)
            {
                return false;
            }

            // remove product from database
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return true;
        }








    }
}
