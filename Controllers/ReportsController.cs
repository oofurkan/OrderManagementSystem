using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagementSystem.Data;
using OrderManagementSystem.Attributes;

namespace OrderManagementSystem.Controllers
{
    [RequireLogin]
    public class ReportsController : Controller
    {
        private readonly AppDbContext _context;

        public ReportsController(AppDbContext context)
        {
            _context = context;
        }

        // Ana rapor sayfası
        public IActionResult Index()
        {
            ViewBag.Stocks = _context.Stocks.Where(s => s.IsActive).ToList();
            return View();
        }

        // 1. Belirli ürünü alan müşteriler listesi
        public async Task<IActionResult> CustomersByProduct(int? stockId)
        {
            if (stockId == null)
            {
                return RedirectToAction(nameof(Index));
            }

            var stock = await _context.Stocks.FindAsync(stockId);
            if (stock == null)
            {
                return NotFound();
            }

            var customers = await _context.Customers
                .Where(c => c.Orders.Any(o => 
                    o.OrderDetails.Any(od => od.StockId == stockId && od.IsActive) && o.IsActive))
                .Select(c => new
                {
                    Customer = c,
                    OrderCount = c.Orders.Count(o => 
                        o.OrderDetails.Any(od => od.StockId == stockId && od.IsActive) && o.IsActive),
                    TotalAmount = c.Orders
                        .Where(o => o.IsActive)
                        .SelectMany(o => o.OrderDetails)
                        .Where(od => od.StockId == stockId && od.IsActive)
                        .Sum(od => od.Amount),
                    TotalSpent = c.Orders
                        .Where(o => o.IsActive)
                        .SelectMany(o => o.OrderDetails)
                        .Where(od => od.StockId == stockId && od.IsActive)
                        .Sum(od => od.Total)
                })
                .ToListAsync();

            ViewBag.Stock = stock;
            ViewBag.Customers = customers;
            return View();
        }

        // 2. Miktarı 1'den fazla siparişler
        public async Task<IActionResult> OrdersWithMultipleQuantity()
        {
            var orders = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Stock)
                .Where(o => o.IsActive && o.OrderDetails.Any(od => od.Amount > 1 && od.IsActive))
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }

        // 3. Fatura ve teslimat adresi farklı müşteriler
        public async Task<IActionResult> CustomersDifferentAddresses()
        {
            var customers = await _context.Customers
                .Include(c => c.Addresses)
                .Include(c => c.Orders)
                .Where(c => c.IsActive && c.Addresses.Count >= 2)
                .ToListAsync();

            // Fatura ve teslimat adresi farklı olanları filtrele
            var filteredCustomers = customers
                .Where(c =>
                {
                    var invoiceAddr = c.Addresses.FirstOrDefault(a => a.AddressType == "Invoice" && a.IsActive);
                    var deliveryAddr = c.Addresses.FirstOrDefault(a => a.AddressType == "Delivery" && a.IsActive);
                    return invoiceAddr != null && deliveryAddr != null &&
                           (invoiceAddr.City != deliveryAddr.City ||
                            invoiceAddr.Town != deliveryAddr.Town ||
                            invoiceAddr.Address != deliveryAddr.Address);
                })
                .ToList();

            return View(filteredCustomers);
        }

        // 4. Belirli isimli müşterinin siparişleri
        public async Task<IActionResult> OrdersByCustomerName(string customerName)
        {
            if (string.IsNullOrEmpty(customerName))
            {
                return RedirectToAction(nameof(Index));
            }

            var orders = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.DeliveryAddress)
                .Include(o => o.InvoiceAddress)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Stock)
                .Where(o => o.Customer.CustomerName.Contains(customerName) && o.IsActive)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            ViewBag.CustomerName = customerName;
            ViewBag.TotalOrders = orders.Count;
            ViewBag.TotalRevenue = orders.Sum(o => o.TotalPrice);

            return View(orders);
        }

        // 5. Şehre göre sipariş sayısı
        public async Task<IActionResult> OrdersByCity(string city)
        {
            if (string.IsNullOrEmpty(city))
            {
                // Tüm şehirleri listele
                var allCities = await _context.CustomerAddresses
                    .Where(a => a.IsActive)
                    .Select(a => a.City)
                    .Distinct()
                    .OrderBy(c => c)
                    .ToListAsync();

                ViewBag.Cities = allCities;
                return View("CitySelection");
            }

            var orders = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.DeliveryAddress)
                .Include(o => o.InvoiceAddress)
                .Include(o => o.OrderDetails)
                .Where(o => o.IsActive && 
                    (o.DeliveryAddress.City == city || o.InvoiceAddress.City == city))
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            ViewBag.City = city;
            ViewBag.OrderCount = orders.Count;
            ViewBag.TotalRevenue = orders.Sum(o => o.TotalPrice);
            ViewBag.DeliveryCount = orders.Count(o => o.DeliveryAddress.City == city);
            ViewBag.InvoiceCount = orders.Count(o => o.InvoiceAddress.City == city);

            return View(orders);
        }

        // Genel istatistikler
        public async Task<IActionResult> Statistics()
        {
            var stats = new
            {
                TotalCustomers = await _context.Customers.CountAsync(c => c.IsActive),
                TotalOrders = await _context.Orders.CountAsync(o => o.IsActive),
                TotalProducts = await _context.Stocks.CountAsync(s => s.IsActive),
                TotalRevenue = await _context.Orders.Where(o => o.IsActive).SumAsync(o => o.TotalPrice),
                TotalAddresses = await _context.CustomerAddresses.CountAsync(a => a.IsActive),
                
                TopProducts = await _context.OrderDetails
                    .Where(od => od.IsActive)
                    .GroupBy(od => od.Stock)
                    .Select(g => new
                    {
                        Stock = g.Key,
                        TotalQuantity = g.Sum(od => od.Amount),
                        TotalRevenue = g.Sum(od => od.Total),
                        OrderCount = g.Count()
                    })
                    .OrderByDescending(x => x.TotalRevenue)
                    .Take(10)
                    .ToListAsync(),

                TopCustomers = await _context.Customers
                    .Where(c => c.IsActive)
                    .Select(c => new
                    {
                        Customer = c,
                        OrderCount = c.Orders.Count(o => o.IsActive),
                        TotalSpent = c.Orders.Where(o => o.IsActive).Sum(o => o.TotalPrice)
                    })
                    .OrderByDescending(x => x.TotalSpent)
                    .Take(10)
                    .ToListAsync()
            };

            ViewBag.Stats = stats;
            return View();
        }
    }
}
