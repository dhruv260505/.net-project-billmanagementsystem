using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BillManagementSystem.Data;
using BillManagementSystem.Models;

namespace BillManagementSystem.Controllers
{
    [Route("ProductStocks")]
    public class ProductStocksController : Controller
    {
        private readonly AppDbContext _context;

        public ProductStocksController(AppDbContext context)
        {
            _context = context;
        }


        [HttpGet("")]
        public async Task<IActionResult> Index(string searchString, int page = 1)
        {
            int pageSize = 10;
            var productStocks = _context.ProductStocks.Include(p => p.Product).AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                productStocks = productStocks.Where(p => p.Product != null && p.Product.Name.Contains(searchString));
            }

            var paginatedList = await PaginatedList<ProductStock>.CreateAsync(productStocks, page, pageSize);
            ViewBag.SearchString = searchString;
            return View(paginatedList);
        }


        [HttpGet("Details/{id}")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var productStock = await _context.ProductStocks
                .Include(p => p.Product)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (productStock == null)
            {
                return NotFound();
            }

            return View(productStock);
        }

        [HttpGet("Create")]
        public IActionResult Create()
        {
            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Name");
            return View();
        }

        
        [HttpPost("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductStock productStock)
        {
            if (ModelState.IsValid)
            {
                productStock.AddedDate = DateTime.Now;
                productStock.RemainingQty = productStock.Quantity;
                _context.Add(productStock);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Name", productStock.ProductId);
            return View(productStock);
        }

        [HttpGet("Edit/{id}")]
        public async Task<IActionResult> Edit(int? id)
        {
            var productStock = await _context.ProductStocks
         .Include(ps => ps.Product) // <-- this is essential
         .FirstOrDefaultAsync(ps => ps.Id == id);

            if (productStock == null)
            {
                return NotFound();
            }

            return View(productStock);
        }

        [HttpPost("Edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,  ProductStock productStock)
        {
            if (id != productStock.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var existingProductStock = await _context.ProductStocks
                                                     .Include(p => p.Product)
                                                     .FirstOrDefaultAsync(m => m.Id == id);
                    if (existingProductStock is not null)
                    {
                        var totalUsedQuantity = existingProductStock.Quantity - existingProductStock.RemainingQty;

                        // Update properties
                        existingProductStock.Quantity = productStock.Quantity;
                        existingProductStock.RemainingQty = productStock.Quantity - totalUsedQuantity;
                        existingProductStock.LastModifiedAt = DateTime.Now;
                        existingProductStock.BuyingPrice = productStock.BuyingPrice;
                        _context.Update(existingProductStock);
                        await _context.SaveChangesAsync();
                    }
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductStockExists(productStock.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Name", productStock.ProductId);
            return View(productStock);
        }

        [HttpGet("Delete/{id}")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var productStock = await _context.ProductStocks
                .Include(p => p.Product)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (productStock == null)
            {
                return NotFound();
            }

            return View(productStock);
        }

        [HttpPost("Delete/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var productStock = await _context.ProductStocks.FindAsync(id);
            if (productStock != null)
            {
                _context.ProductStocks.Remove(productStock);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProductStockExists(int id)
        {
            return _context.ProductStocks.Any(e => e.Id == id);
        }
    }
}
