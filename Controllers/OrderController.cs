using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagementSystem.Data;
using OrderManagementSystem.Models;
using OrderManagementSystem.Attributes;

namespace OrderManagementSystem.Controllers
{
    [RequireLogin]
    public class OrderController : Controller
    {
        private readonly AppDbContext _context;

        public OrderController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var orders = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.DeliveryAddress)
                .Include(o => o.InvoiceAddress)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Stock)
                .Where(o => o.IsActive)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Customers = await _context.Customers
                .Include(c => c.Addresses)
                .Where(c => c.IsActive)
                .ToListAsync();
            
            ViewBag.Stocks = await _context.Stocks
                .Where(s => s.IsActive)
                .ToListAsync();

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Order order)
        {
            // ModelState validation'ı bypass et - complex model binding için
            if (order.CustomerId == 0 || order.InvoiceAddressId == 0 || order.DeliveryAddressId == 0)
            {
                ViewBag.Customers = await _context.Customers
                    .Include(c => c.Addresses)
                    .Where(c => c.IsActive)
                    .ToListAsync();
                
                ViewBag.Stocks = await _context.Stocks
                    .Where(s => s.IsActive)
                    .ToListAsync();

                TempData["Error"] = "Lütfen tüm zorunlu alanları doldurun.";
                return View(order);
            }

            // Sipariş numarası oluştur (sıralı format)
            var lastOrder = await _context.Orders
                .OrderByDescending(o => o.OrderId)
                .FirstOrDefaultAsync();
            
            int nextNumber = 1;
            if (lastOrder != null && !string.IsNullOrEmpty(lastOrder.OrderNo))
            {
                // Son sipariş numarasından sayıyı çıkar (ORD-2024-0001 -> 1)
                var parts = lastOrder.OrderNo.Split('-');
                if (parts.Length >= 3 && int.TryParse(parts[2], out int lastNum))
                {
                    nextNumber = lastNum + 1;
                }
            }
            
            order.OrderNo = $"ORD-{DateTime.Now:yyyy}-{nextNumber:D4}"; // ORD-2025-0001 formatı
            order.OrderDate = DateTime.Now;
            order.IsActive = true;

            // OrderDetails için fiyat bilgilerini Stock'tan al
            decimal totalPrice = 0;
            foreach (var detail in order.OrderDetails)
            {
                var stock = await _context.Stocks.FindAsync(detail.StockId);
                if (stock != null)
                {
                    detail.UnitPrice = stock.Price;
                    detail.Tax = stock.Tax;
                    detail.Total = detail.Amount * detail.UnitPrice * (1 + detail.Tax / 100);
                    totalPrice += detail.Total;
                }
            }
            order.TotalPrice = totalPrice;

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Sipariş başarıyla oluşturuldu!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.DeliveryAddress)
                .Include(o => o.InvoiceAddress)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Stock)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            ViewBag.Customers = await _context.Customers
                .Include(c => c.Addresses)
                .Where(c => c.IsActive)
                .ToListAsync();

            return View(order);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Order order)
        {
            if (id != order.OrderId)
            {
                return NotFound();
            }

            // Validation bypass - complex model
            if (order.CustomerId == 0 || order.InvoiceAddressId == 0 || order.DeliveryAddressId == 0)
            {
                ViewBag.Customers = await _context.Customers
                    .Include(c => c.Addresses)
                    .Where(c => c.IsActive)
                    .ToListAsync();

                TempData["Error"] = "Lütfen tüm zorunlu alanları doldurun.";
                return View(order);
            }

            // OrderDetails için fiyat bilgilerini Stock'tan güncelle
            decimal totalPrice = 0;
            foreach (var detail in order.OrderDetails)
            {
                var stock = await _context.Stocks.FindAsync(detail.StockId);
                if (stock != null)
                {
                    detail.UnitPrice = stock.Price;
                    detail.Tax = stock.Tax;
                    detail.Total = detail.Amount * detail.UnitPrice * (1 + detail.Tax / 100);
                    totalPrice += detail.Total;
                }
            }
            order.TotalPrice = totalPrice;

            try
            {
                _context.Update(order);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OrderExists(order.OrderId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            TempData["Success"] = "Sipariş başarıyla güncellendi!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Customer)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                order.IsActive = false;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool OrderExists(int id)
        {
            return _context.Orders.Any(e => e.OrderId == id);
        }

        // API endpoint'leri
        [HttpGet]
        public async Task<IActionResult> GetCustomerOrders(int customerId)
        {
            var orders = await _context.Orders
                .Where(o => o.CustomerId == customerId && o.IsActive)
                .Select(o => new { o.OrderId, o.OrderNo, o.OrderDate, o.TotalPrice })
                .ToListAsync();

            return Json(orders);
        }

        [HttpGet]
        public async Task<IActionResult> GetStockInfo(int stockId)
        {
            var stock = await _context.Stocks
                .Where(s => s.StockId == stockId && s.IsActive)
                .Select(s => new { s.StockName, s.Price, s.Tax, s.Unit })
                .FirstOrDefaultAsync();

            return Json(stock);
        }
    }
}

