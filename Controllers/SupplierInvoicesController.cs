using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BillManagementSystem.Data;
using BillManagementSystem.Models;

namespace BillManagementSystem.Controllers
{
    [Route("SupplierInvoices")]
    public class SupplierInvoicesController : Controller
    {
        private readonly AppDbContext _context;

        public SupplierInvoicesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("")]
        public async Task<IActionResult> Index(string searchString, int page = 1)
        {
            int pageSize = 10;
            var appDbContext = _context.SupplierInvoices.Include(b => b.Supplier).AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                appDbContext = appDbContext.Where(p => p.Supplier != null && p.Supplier.SupplierName.Contains(searchString));

            }

            var paginatedList = await PaginatedList<SupplierInvoice>.CreateAsync(appDbContext, page, pageSize);
            ViewBag.SearchString = searchString;
            return View(paginatedList);
        }

        // GET: SupplierInvoices/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var supplierInvoice = await _context.SupplierInvoices
                .Include(s => s.Product)
                .Include(s => s.Supplier)
                .FirstOrDefaultAsync(m => m.InvoiceId == id);
            if (supplierInvoice == null)
            {
                return NotFound();
            }

            return View(supplierInvoice);
        }

        // GET: SupplierInvoices/Create
        public IActionResult Create()
        {
            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Name");
            ViewData["SupplierId"] = new SelectList(_context.Suppliers, "Id", "SupplierMobileNumber");
            return View();
        }

        // POST: SupplierInvoices/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SupplierInvoice supplierInvoice)
        {
            if (ModelState.IsValid)
            {
                _context.Add(supplierInvoice);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Name", supplierInvoice.ProductId);
            ViewData["SupplierId"] = new SelectList(_context.Suppliers, "Id", "SupplierMobileNumber", supplierInvoice.SupplierId);
            return View(supplierInvoice);
        }

        // GET: SupplierInvoices/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var supplierInvoice = await _context.SupplierInvoices.FindAsync(id);
            if (supplierInvoice == null)
            {
                return NotFound();
            }
            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Name", supplierInvoice.ProductId);
            ViewData["SupplierId"] = new SelectList(_context.Suppliers, "Id", "SupplierMobileNumber", supplierInvoice.SupplierId);
            return View(supplierInvoice);
        }

        // POST: SupplierInvoices/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("InvoiceId,SupplierId,ProductId,Quantity,InvoiceDate,PaidAmount,RemainingAmount,TotalAmount,LastModifiedAt")] SupplierInvoice supplierInvoice)
        {
            if (id != supplierInvoice.InvoiceId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(supplierInvoice);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SupplierInvoiceExists(supplierInvoice.InvoiceId))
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
            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Name", supplierInvoice.ProductId);
            ViewData["SupplierId"] = new SelectList(_context.Suppliers, "Id", "SupplierMobileNumber", supplierInvoice.SupplierId);
            return View(supplierInvoice);
        }

        // GET: SupplierInvoices/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var supplierInvoice = await _context.SupplierInvoices
                .Include(s => s.Product)
                .Include(s => s.Supplier)
                .FirstOrDefaultAsync(m => m.InvoiceId == id);
            if (supplierInvoice == null)
            {
                return NotFound();
            }

            return View(supplierInvoice);
        }

        // POST: SupplierInvoices/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var supplierInvoice = await _context.SupplierInvoices.FindAsync(id);
            if (supplierInvoice != null)
            {
                _context.SupplierInvoices.Remove(supplierInvoice);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SupplierInvoiceExists(int id)
        {
            return _context.SupplierInvoices.Any(e => e.InvoiceId == id);
        }
    }
}
