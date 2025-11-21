using BillManagementSystem.Data;

using BillManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SelectPdf;
using System.Text;

namespace BillManagementSystem.Controllers
{
    [Route("BillProfitSummary")]
    public class BillProfitSummaryController : Controller
    {
        private readonly AppDbContext _context;
       

        public BillProfitSummaryController(AppDbContext context)
        {
            _context = context;
           
        }

        // ✅ Customer-wise Profit Action
        [HttpPost("CalculateCustomerProfit")]
        public async Task<IActionResult> CalculateCustomerProfit(ProfitSummaryViewModel model)
        {
            var query = _context.BillProfitSummaries
               .Include(x => x.Customer)
               .AsQueryable();

            if (model.FromDate.HasValue)
                query = query.Where(x => x.CreatedAt >= model.FromDate.Value);

            if (model.ToDate.HasValue)
                query = query.Where(x => x.CreatedAt <= model.ToDate.Value);

            var result = await query.ToListAsync();

            var grouped = result
                .Where(x => x.Customer != null)
                .GroupBy(x => x.Customer.CustomerName)
                .Select(g => new ProfitSummaryViewModel.CustomerProfit
                {
                    CustomerName = g.Key,
                    TotalProfit = g.Sum(x => x.Profit),
                    ProductName = null
                })
                .OrderByDescending(x => x.TotalProfit)
                .ToList();

            model.CustomerProfits = grouped;
            return View("Index", model); // return to same view
        }

        // ✅ Product-wise Profit Action
        [HttpPost("CalculateProductProfit")]
        public async Task<IActionResult> CalculateProductProfit(ProfitSummaryViewModel model)
        {
            var query = _context.BillItems
       .Include(x => x.Product)
       .AsQueryable();

            if (model.FromDate.HasValue)
                query = query.Where(x => x.CreatedAt >= model.FromDate.Value);

            if (model.ToDate.HasValue)
                query = query.Where(x => x.CreatedAt <= model.ToDate.Value);

            // Materialize first to avoid EF translation issues
            var result = await query.ToListAsync();

            var grouped = result
                .Where(x => x.Product != null)
                .GroupBy(x => x.Product.Name)
                .Select(g => new ProfitSummaryViewModel.CustomerProfit
                {
                    CustomerName = null, // not needed here
                    ProductName = g.Key,
                    TotalProfit = g.Sum(x => (x.SellingPrice - x.BuyingPrice) * x.SellingQuantity)
                })
                .OrderByDescending(x => x.TotalProfit)
                .ToList();

            model.CustomerProfits = grouped;

            return View("Index", model);
          // return to same view
        }

        [HttpPost("ExportPdf")]
        public async Task<IActionResult> ExportPdf(ProfitSummaryViewModel model)
        {
            // 📌 Fetch Customer Profit
            var customerQuery = _context.BillProfitSummaries.Include(x => x.Customer).AsQueryable();
            if (model.FromDate.HasValue)
                customerQuery = customerQuery.Where(x => x.CreatedAt >= model.FromDate.Value);
            if (model.ToDate.HasValue)
                customerQuery = customerQuery.Where(x => x.CreatedAt <= model.ToDate.Value);

            var customerResults = await customerQuery.ToListAsync();
            var customerProfits = customerResults
                .Where(x => x.Customer != null)
                .GroupBy(x => x.Customer.CustomerName)
                .Select(g => new ProfitSummaryViewModel.CustomerProfit
                {
                    CustomerName = g.Key,
                    TotalProfit = g.Sum(x => x.Profit)
                }).ToList();

            // 📌 Fetch Product Profit
            var productQuery = _context.BillItems.Include(x => x.Product).AsQueryable();
            if (model.FromDate.HasValue)
                productQuery = productQuery.Where(x => x.CreatedAt >= model.FromDate.Value);
            if (model.ToDate.HasValue)
                productQuery = productQuery.Where(x => x.CreatedAt <= model.ToDate.Value);

            var productResults = await productQuery.ToListAsync();
            var productProfits = productResults
                .Where(x => x.Product != null)
                .GroupBy(x => x.Product.Name)
                .Select(g => new ProfitSummaryViewModel.CustomerProfit
                {
                    ProductName = g.Key,
                    TotalProfit = g.Sum(x => (x.SellingPrice - x.BuyingPrice) * x.SellingQuantity)
                }).ToList();

            // 🧾 Create Combined HTML
            var html = $@"
<h2 style='text-align:center;'>💼 Profit Summary</h2>
<p>Date Range: {model.FromDate?.ToShortDateString()} to {model.ToDate?.ToShortDateString()}</p>";

            // 👤 Customer Table
            html += "<h3>📋 Customer Profit</h3><table border='1' cellpadding='5' cellspacing='0' width='100%'><tr><th>Customer</th><th>Total Profit (₹)</th></tr>";
            if (customerProfits.Any())
            {
                foreach (var item in customerProfits)
                {
                    html += $"<tr><td>{item.CustomerName}</td><td>{item.TotalProfit:0.00}</td></tr>";
                }
                html += $"<tr><td><b>Total</b></td><td><b>{customerProfits.Sum(x => x.TotalProfit):0.00}</b></td></tr>";
            }
            else
            {
                html += "<tr><td colspan='2'>No customer data found.</td></tr>";
            }
            html += "</table><br/>";

            // 📦 Product Table
            html += "<h3>📦 Product Profit</h3><table border='1' cellpadding='5' cellspacing='0' width='100%'><tr><th>Product</th><th>Total Profit (₹)</th></tr>";
            if (productProfits.Any())
            {
                foreach (var item in productProfits)
                {
                    html += $"<tr><td>{item.ProductName}</td><td>{item.TotalProfit:0.00}</td></tr>";
                }
                html += $"<tr><td><b>Total</b></td><td><b>{productProfits.Sum(x => x.TotalProfit):0.00}</b></td></tr>";
            }
            else
            {
                html += "<tr><td colspan='2'>No product data found.</td></tr>";
            }
            html += "</table>";

            // 🖨️ Convert to PDF
            HtmlToPdf converter = new HtmlToPdf();
            PdfDocument doc = converter.ConvertHtmlString(html);
            byte[] pdf = doc.Save();
            doc.Close();

            return File(pdf, "application/pdf", "Customer_Product_Profit_Summary.pdf");
        }




        [HttpGet]
        public IActionResult Index()
        {
            return View(new ProfitSummaryViewModel());
        }
    }
}
