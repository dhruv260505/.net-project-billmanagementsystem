using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BillManagementSystem.Data;
using BillManagementSystem.Models;

namespace BillManagementSystem.Controllers
{
    [Route("BillCustomerMappings")]
    public class BillCustomerMappingsController : Controller
    {
        private readonly AppDbContext _context;

        public BillCustomerMappingsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("")]
        public async Task<IActionResult> Index(string searchString, int page = 1 )
        {
            int pageSize = 10;
            var appDbContext = _context.BillCustomerMappings.Include(b => b.Customer).AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                appDbContext = appDbContext.Where(p => p.Customer != null && p.Customer.CustomerName.Contains(searchString));
              
            }

            var paginatedList = await PaginatedList<BillCustomerMapping>.CreateAsync(appDbContext, page, pageSize);
            ViewBag.SearchString = searchString;
            return View(paginatedList);
           
        }

        [HttpPost("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BillCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (model.PaidAmount > model.TotalAmount)
            {
                ModelState.AddModelError("", $"Paid amount should not be greater than total amount");
                return View(model);
            }

            // Step 0: Validate stock for each product
            foreach (var item in model.Products)
            {
                var availableQty = await _context.ProductStocks
                    .Where(ps => ps.ProductId == item.ProductId && ps.RemainingQty > 0)
                    .SumAsync(ps => (int?)ps.RemainingQty) ?? 0;

                if (item.SellingQuantity > availableQty)
                {
                    var product = await _context.Products.FindAsync(item.ProductId);
                    ModelState.AddModelError("", $"Insufficient stock for '{product?.Name ?? "Unknown"}'. Available: {availableQty}, Requested: {item.SellingQuantity}");
                    return View(model);
                }
            }

           

            // Step 1: Save Bill Header
            // Step 1: Save Bill Header
            var bill = new BillCustomerMapping
            {
                CustomerId = model.CustomerId,
                TotalAmount = model.TotalAmount,
                PaidAmount = model.PaidAmount,
                RemainingAmount = model.TotalAmount - model.PaidAmount,
                CreatedAt = DateTime.Now
            };

            _context.BillCustomerMappings.Add(bill);
            await _context.SaveChangesAsync();


            decimal totalBuying = 0;
            decimal totalSelling = 0;


            // Step 2: Save Bill Items and Deduct Stock
            foreach (var item in model.Products)
            {
                totalSelling += item.SellingPrice * item.SellingQuantity;

                 var stock = await _context.ProductStocks
     .FirstOrDefaultAsync(p => p.ProductId == item.ProductId);


                if (stock != null && stock.RemainingQty >= item.SellingQuantity)
                {

                    stock.RemainingQty -= item.SellingQuantity;
                    _context.ProductStocks.Update(stock);

                    totalBuying += stock.BuyingPrice * item.SellingQuantity;

                    var billItem = new BillItem
                    {
                        BillId = bill.BillId,
                        ProductId = item.ProductId,
                        SellingQuantity = item.SellingQuantity,
                        SellingPrice = item.SellingPrice,
                        BuyingPrice = stock.BuyingPrice,
                        CreatedAt = DateTime.Now
                    };

                    _context.BillItems.Add(billItem);
                }

                var profitSummary = new BillProfitSummary
                {
                    BillId = bill.BillId,
                    CustomerId = model.CustomerId,
                    TotalBuyingPrice = totalBuying,
                    TotalSellingPrice = totalSelling,
                    CreatedAt = DateTime.Now
                };

                _context.BillProfitSummaries.Add(profitSummary);
            }

            // Save stock updates + bill items
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        [HttpGet("Details/{id}")]
        public async Task<IActionResult> Details(int id)
{
    var bill = await _context.BillCustomerMappings
        .Include(b => b.Customer)
        .Include(b => b.BillItems)
            .ThenInclude(i => i.Product)
        .FirstOrDefaultAsync(m => m.BillId == id);

    if (bill == null)
        return NotFound();

    return View(bill);
}


        [HttpGet("Create")]
        public IActionResult Create()
        {
            ViewData["CustomerId"] = new SelectList(_context.Customers, "Id", "CustomerName");
            return View();
        }


        [HttpGet("Edit/{id}")]

        public async Task<IActionResult> Edit(int id)
        {
            var bill = await _context.BillCustomerMappings
        .Include(b => b.Customer)
        .Include(b => b.BillItems)
        .ThenInclude(bi => bi.Product)
        .FirstOrDefaultAsync(b => b.BillId == id);

            if (bill == null)
            {
                return NotFound();
            }

            var viewModel = new BillEditViewModel
            {
                BillId = bill.BillId,
                CustomerId = bill.CustomerId,
                CustomerName = bill.Customer.CustomerName,
                TotalAmount = bill.TotalAmount,
                PaidAmount = bill.PaidAmount,
                BillProducts = bill.BillItems.Select(item => new BillProductViewModel
                {
                    ProductId = item.ProductId,
                    SellingPrice = item.SellingPrice,
                    ProductName = item.Product.Name,
                    SellingQuantity = item.SellingQuantity
                }).ToList()
            };

            return View(viewModel);
        }



        [HttpPost("Edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, BillEditViewModel billCustomerMapping)
        {


            if (billCustomerMapping.PaidAmount > billCustomerMapping.TotalAmount)
            {
                ModelState.AddModelError("", $"Paid amount should not be greater than total amount");
                return View(billCustomerMapping);
            }


            var bill = await _context.BillCustomerMappings
                        .FirstOrDefaultAsync(b => b.BillId == id);

            if (bill == null)
                return NotFound();

            var existingItems = await _context.BillItems
                                    .Where(bi => bi.BillId == id)
                                    .ToListAsync();


            // Revert stock from old BillItems
            foreach (var oldItem in existingItems)
            {
                var stock = await _context.ProductStocks
                                .FirstOrDefaultAsync(ps => ps.ProductId == oldItem.ProductId);

                if (stock != null)
                {
                    stock.RemainingQty += oldItem.SellingQuantity;
                    _context.ProductStocks.Update(stock);
                }
            }

            // Remove old BillItems
            _context.BillItems.RemoveRange(existingItems);
            await _context.SaveChangesAsync();

            // Update Bill Header
            bill.TotalAmount = billCustomerMapping.TotalAmount;
            bill.PaidAmount = billCustomerMapping.PaidAmount;
            bill.RemainingAmount = billCustomerMapping.TotalAmount - billCustomerMapping.PaidAmount;

            _context.BillCustomerMappings.Update(bill);

            // Add updated BillItems and adjust stock
            decimal totalBuying = 0;
            decimal totalSelling = 0;

            foreach (var item in billCustomerMapping.BillProducts)
            {
                var stock = await _context.ProductStocks
                                .FirstOrDefaultAsync(ps => ps.ProductId == item.ProductId);

                if (stock == null || stock.RemainingQty < item.SellingQuantity)
                {
                    ModelState.AddModelError("", $"Insufficient stock for Product ID {item.ProductId}");
                    return View(billCustomerMapping);
                }

                // Deduct updated quantity from stock
                stock.RemainingQty -= item.SellingQuantity;
                _context.ProductStocks.Update(stock);

                totalSelling += item.SellingPrice * item.SellingQuantity ;
                totalBuying += stock.BuyingPrice * item.SellingQuantity;

                var billItem = new BillItem
                {
                    BillId = bill.BillId,
                    ProductId = item.ProductId,
                    SellingQuantity = item.SellingQuantity,
                    SellingPrice = item.SellingPrice,
                    BuyingPrice = stock.BuyingPrice,
                    CreatedAt = DateTime.Now
                };

                _context.BillItems.Add(billItem);
            }

            // Update Profit Summary
            var profit = await _context.BillProfitSummaries
                            .FirstOrDefaultAsync(p => p.BillId == bill.BillId);

            if (profit != null)
            {
                profit.TotalBuyingPrice = totalBuying;
                profit.TotalSellingPrice = totalSelling;
                profit.CreatedAt = DateTime.Now;
                _context.BillProfitSummaries.Update(profit);
            }
            else
            {
                ModelState.AddModelError("", "Error occurred while updating the bill");
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        [HttpGet("Delete/{id}")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var billCustomerMapping = await _context.BillCustomerMappings
                .Include(b => b.Customer)
                .FirstOrDefaultAsync(m => m.BillId == id);
            if (billCustomerMapping == null)
            {
                return NotFound();
            }

            return View(billCustomerMapping);
        }

        [HttpPost("Delete/{id}")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var bill = await _context.BillCustomerMappings
          .Include(b => b.BillItems)
          .FirstOrDefaultAsync(b => b.BillId == id);

            if (bill == null)
            {
                return NotFound();
            }

            // Restore stock quantities for each product in this bill
            foreach (var item in bill.BillItems)
            {
                var stock = await _context.ProductStocks
                    .FirstOrDefaultAsync(ps => ps.ProductId == item.ProductId);

                if (stock != null)
                {
                    stock.RemainingQty += item.SellingQuantity;
                    _context.ProductStocks.Update(stock);
                }
            }

            // Delete related BillItems
            _context.BillItems.RemoveRange(bill.BillItems);

            // Delete BillProfitSummary
            var profitSummary = await _context.BillProfitSummaries
                .FirstOrDefaultAsync(p => p.BillId == id);

            if (profitSummary != null)
            {
                _context.BillProfitSummaries.Remove(profitSummary);
            }

            // Delete the bill
            _context.BillCustomerMappings.Remove(bill);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
