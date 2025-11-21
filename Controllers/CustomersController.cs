using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BillManagementSystem.Data;
using BillManagementSystem.Models;

namespace BillManagementSystem.Controllers
{
    [Route("Customers")]
    public class CustomersController : Controller
    {
        private readonly AppDbContext _context;

        public CustomersController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("")]
        public async Task<IActionResult> Index(string searchString, int page = 1)
        {
            int pageSize = 10;
            var customers = from p in _context.Customers
                           select p;

            if (!string.IsNullOrEmpty(searchString))
            {
                customers = customers.Where(p => p.CustomerName.Contains(searchString));
            }

            var paginatedList = await PaginatedList<Customer>.CreateAsync(customers, page, pageSize);
            ViewBag.SearchString = searchString;
            return View(paginatedList);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search(string term)
        {
            var result = await _context.Customers
                .Where(p => p.CustomerName.Contains(term))
                .Select(p => new { id = p.Id, name = p.CustomerName })
                .ToListAsync();

            return Json(result);
        }

        [HttpGet("Details/{id}")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer = await _context.Customers
                .FirstOrDefaultAsync(m => m.Id == id);
            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }


        [HttpGet("Create")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Customer customer)
        {
            if (ModelState.IsValid)
            {
                _context.Add(customer);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(customer);
        }

        [HttpGet("Edit/{id}")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound();
            }
            return View(customer);
        }

        
        [HttpPost("Edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Customer customer)
        {

            if (ModelState.IsValid)
            {
                try
                {
                    var existingCustomer = await _context.Customers
                                                     .FirstOrDefaultAsync(m => m.Id == id);
                    if (existingCustomer is not null)
                    {
                        existingCustomer.CustomerName = customer.CustomerName;
                        existingCustomer.MobileNumber = customer.MobileNumber;
                        existingCustomer.Address = customer.Address;
                        existingCustomer.LastModifiedAt = DateTime.Now;
                        _context.Update(existingCustomer);
                        await _context.SaveChangesAsync();
                    }
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CustomerExists(customer.Id))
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
            return View(customer);
        }

        [HttpGet("Delete/{id}")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer = await _context.Customers
                .FirstOrDefaultAsync(m => m.Id == id);
            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }

        // POST: Customers/Delete/5
        [HttpPost("Delete/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer != null)
            {
                _context.Customers.Remove(customer);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CustomerExists(int id)
        {
            return _context.Customers.Any(e => e.Id == id);
        }
    }
}
