
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoreFlow.Models;
using StoreFlow.Data;
using Microsoft.AspNetCore.Mvc.Rendering;

public class ProductsController : Controller
{
    private readonly AppDbContext _context;

    public ProductsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: PRODUCTS
    public async Task<IActionResult> Index()    
    {
        var products = await _context.Products
            .Include(p => p.Category)
            .ToListAsync();

        return View(products);
    }

    // GET: PRODUCTS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var product = await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }

    // GET: PRODUCTS/Create
    public IActionResult Create()
    {
        ViewData["CategoryId"] = new SelectList(
            _context.Categories,
            "Id",
            "Name");

        return View();
    }

    // POST: PRODUCTS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Description,Price,StockQuantity,Notes,SKU,Barcode,CategoryId")] Product product)
    {
        if (ModelState.IsValid)
        {
            // Renove unnecessary spaces
            product.SKU = product.SKU.Trim();
            product.Barcode = string.IsNullOrWhiteSpace(product.Barcode) ? null : product.Barcode.Trim();




            // Check if SKU already exists
            bool skuExists = await _context.Products
                .AnyAsync(p => p.SKU == product.SKU);

            if (skuExists)
            {
                ModelState.AddModelError("SKU", "This SKU already exists.");
            }




            // Check if Barcode already exists
            if(product.Barcode != null)
            {
                bool barcodeExists = await _context.Products
                    .AnyAsync(p => p.Barcode == product.Barcode);
                
                if(barcodeExists)
                {
                    ModelState.AddModelError("Barcode", "This barcode already exists.");
                }
            }




            // Check if selected category exists
            bool categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == product.CategoryId);

            if (!categoryExists)
            {
                ModelState.AddModelError(
                    "CategoryId", "Select a valid category.");
            }

            if (ModelState.IsValid)
            {
                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
        }




        // Recreate dropdown when validation fails
        ViewData["CategoryId"] = new SelectList(
            _context.Categories,
            "Id",
            "Name",
            product.CategoryId);

        return View(product);
    }

    // GET: PRODUCTS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var product = await _context.Products.FindAsync(id);
        if (product == null)
        {
            return NotFound();
        }

        ViewData["CategoryId"] = new SelectList(
              _context.Categories,
              "Id",
              "Name",
              product.CategoryId);


        return View(product);
    }

    // POST: PRODUCTS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Name,Description,Price,StockQuantity,Notes,SKU,Barcode,CategoryId")] Product product)
    {
        if (id != product.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            product.SKU = product.SKU.Trim();
            product.Barcode = string.IsNullOrWhiteSpace(product.Barcode) ? null : product.Barcode.Trim();

            bool skuExists = await _context.Products
                .AnyAsync(p => p.SKU == product.SKU && p.Id != product.Id);

            if (skuExists)
            {
                ModelState.AddModelError("SKU", "This SKU already exists.");
            }

            if (product.Barcode != null)
            {
                bool barcodeExists = await _context.Products
                    .AnyAsync(p => p.Barcode == product.Barcode
                        && p.Id != product.Id);

                if (barcodeExists)
                {
                    ModelState.AddModelError(
                        "Barcode", "This barcode already exists.");
                }
            }

            bool categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == product.CategoryId);

            if (!categoryExists)
            {
                ModelState.AddModelError(
                    "CategoryId", "Select a valid category.");
            }

            if (ModelState.IsValid)
            {
                var existingProduct = await _context.Products
                    .FindAsync(product.Id);

                if (existingProduct == null)
                {
                    return NotFound();
                }

                // Update only editable fields
                existingProduct.Name = product.Name;
                existingProduct.Description = product.Description;
                existingProduct.Price = product.Price;
                existingProduct.StockQuantity = product.StockQuantity;
                existingProduct.Notes = product.Notes;
                existingProduct.SKU = product.SKU;
                existingProduct.Barcode = product.Barcode;
                existingProduct.CategoryId = product.CategoryId;

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
        }

        ViewData["CategoryId"] = new SelectList(
            _context.Categories,
            "Id",
            "Name",
            product.CategoryId);

        return View(product);
    }



    // GET: PRODUCTS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var product = await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }

    // POST: PRODUCTS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product != null)
        {
            _context.Products.Remove(product);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ProductExists(int? id)
    {
        return _context.Products.Any(e => e.Id == id);
    }
}
