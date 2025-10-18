using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagementSystem.Data;
using OrderManagementSystem.Models;
using OrderManagementSystem.Attributes;

namespace OrderManagementSystem.Controllers
{
    [RequireLogin]
    public class StockController : Controller
    {
        private readonly AppDbContext _context;

        public StockController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Stock
        public async Task<IActionResult> Index()
        {
            var stocks = await _context.Stocks
                .Where(s => s.IsActive)
                .OrderBy(s => s.StockName)
                .ToListAsync();

            return View(stocks);
        }

        // GET: Stock/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var stock = await _context.Stocks
                .Include(s => s.OrderDetails)
                    .ThenInclude(od => od.Order)
                        .ThenInclude(o => o.Customer)
                .FirstOrDefaultAsync(s => s.StockId == id);

            if (stock == null)
            {
                return NotFound();
            }

            // Satış istatistikleri
            ViewBag.TotalSales = stock.OrderDetails.Where(od => od.IsActive).Sum(od => od.Amount);
            ViewBag.TotalRevenue = stock.OrderDetails.Where(od => od.IsActive).Sum(od => od.Total);
            ViewBag.OrderCount = stock.OrderDetails.Where(od => od.IsActive).Select(od => od.OrderId).Distinct().Count();
            ViewBag.CustomerCount = stock.OrderDetails
                .Where(od => od.IsActive)
                .Select(od => od.Order.CustomerId)
                .Distinct()
                .Count();

            return View(stock);
        }

        // GET: Stock/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Stock/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Stock stock)
        {
            if (ModelState.IsValid)
            {
                // Barcode benzersizliği kontrolü
                var existingStock = await _context.Stocks
                    .FirstOrDefaultAsync(s => s.Barcode == stock.Barcode);

                if (existingStock != null)
                {
                    ModelState.AddModelError("Barcode", "Bu barkod zaten kayıtlı!");
                    return View(stock);
                }

                stock.IsActive = true;
                _context.Add(stock);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(stock);
        }

        // GET: Stock/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var stock = await _context.Stocks.FindAsync(id);
            if (stock == null)
            {
                return NotFound();
            }

            return View(stock);
        }

        // POST: Stock/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Stock stock)
        {
            if (id != stock.StockId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Barcode benzersizliği kontrolü (kendisi hariç)
                    var existingStock = await _context.Stocks
                        .FirstOrDefaultAsync(s => s.Barcode == stock.Barcode && s.StockId != stock.StockId);

                    if (existingStock != null)
                    {
                        ModelState.AddModelError("Barcode", "Bu barkod zaten başka bir ürüne ait!");
                        return View(stock);
                    }

                    _context.Update(stock);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StockExists(stock.StockId))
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

            return View(stock);
        }

        // GET: Stock/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var stock = await _context.Stocks
                .Include(s => s.OrderDetails)
                .FirstOrDefaultAsync(s => s.StockId == id);

            if (stock == null)
            {
                return NotFound();
            }

            ViewBag.HasOrders = stock.OrderDetails.Any(od => od.IsActive);
            return View(stock);
        }

        // POST: Stock/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var stock = await _context.Stocks.FindAsync(id);
            if (stock != null)
            {
                // Soft delete
                stock.IsActive = false;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool StockExists(int id)
        {
            return _context.Stocks.Any(e => e.StockId == id);
        }
    }
}
