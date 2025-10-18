using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagementSystem.Data;
using OrderManagementSystem.Models;
using OrderManagementSystem.Attributes;

namespace OrderManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [RequireLogin]
    public class ApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ApiController(AppDbContext context)
        {
            _context = context;
        }

        // Belirli ürünü alan müşteriler listesi
        [HttpGet("customers-by-product/{stockId}")]
        public async Task<IActionResult> GetCustomersByProduct(int stockId)
        {
            var customers = await _context.Customers
                .Where(c => c.Orders.Any(o => o.OrderDetails.Any(od => od.StockId == stockId && od.IsActive)))
                .Select(c => new
                {
                    c.CustomerId,
                    c.CustomerName,
                    c.Email,
                    c.Phone,
                    ProductName = _context.Stocks.FirstOrDefault(s => s.StockId == stockId).StockName
                })
                .ToListAsync();

            return Ok(customers);
        }

        // Miktarı 1'den fazla siparişler
        [HttpGet("orders-quantity-greater-than-one")]
        public async Task<IActionResult> GetOrdersWithQuantityGreaterThanOne()
        {
            var orders = await _context.Orders
                .Where(o => o.OrderDetails.Any(od => od.Amount > 1 && od.IsActive))
                .Include(o => o.Customer)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Stock)
                .Select(o => new
                {
                    o.OrderId,
                    o.OrderNo,
                    o.OrderDate,
                    o.TotalPrice,
                    CustomerName = o.Customer.CustomerName,
                    OrderDetails = o.OrderDetails
                        .Where(od => od.Amount > 1)
                        .Select(od => new
                        {
                            od.Amount,
                            od.UnitPrice,
                            od.Total,
                            StockName = od.Stock.StockName
                        })
                })
                .ToListAsync();

            return Ok(orders);
        }

        // Fatura ve teslimat adresi farklı müşteriler
        [HttpGet("customers-different-addresses")]
        public async Task<IActionResult> GetCustomersWithDifferentAddresses()
        {
            var customers = await _context.Customers
                .Where(c => c.IsActive && c.Addresses.Count() >= 2)
                .Select(c => new
                {
                    c.CustomerId,
                    c.CustomerName,
                    c.Email,
                    c.Phone,
                    OrderCount = c.Orders.Count(o => o.IsActive),
                    HasDifferentAddresses = c.Addresses.Any(a => a.AddressType == "Invoice") && 
                                          c.Addresses.Any(a => a.AddressType == "Delivery"),
                    InvoiceAddress = c.Addresses.FirstOrDefault(a => a.AddressType == "Invoice"),
                    DeliveryAddress = c.Addresses.FirstOrDefault(a => a.AddressType == "Delivery")
                })
                .Where(c => c.InvoiceAddress != null && c.DeliveryAddress != null && 
                           c.InvoiceAddress.City != c.DeliveryAddress.City)
                .ToListAsync();

            return Ok(customers);
        }

        // "TLS" adlı müşterinin siparişleri (Örnek olarak "Müşteri 1" kullanıyoruz)
        [HttpGet("customer-orders/{customerName}")]
        public async Task<IActionResult> GetCustomerOrders(string customerName)
        {
            var orders = await _context.Orders
                .Where(o => o.Customer.CustomerName.Contains(customerName) && o.IsActive)
                .Include(o => o.Customer)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Stock)
                .Select(o => new
                {
                    o.OrderId,
                    o.OrderNo,
                    o.OrderDate,
                    o.TotalPrice,
                    CustomerName = o.Customer.CustomerName,
                    OrderDetails = o.OrderDetails
                        .Where(od => od.IsActive)
                        .Select(od => new
                        {
                            od.Amount,
                            od.UnitPrice,
                            od.Total,
                            StockName = od.Stock.StockName
                        })
                })
                .ToListAsync();

            return Ok(orders);
        }

        // İstanbul'a ait sipariş sayısı
        [HttpGet("orders-count-by-city/{cityName}")]
        public async Task<IActionResult> GetOrdersCountByCity(string cityName)
        {
            var ordersCount = await _context.Orders
                .Where(o => o.IsActive && 
                           (o.DeliveryAddress.City == cityName || o.InvoiceAddress.City == cityName))
                .CountAsync();

            var result = new
            {
                City = cityName,
                OrdersCount = ordersCount,
                Message = $"'{cityName}' şehrine ait sipariş sayısı"
            };

            return Ok(result);
        }

        // Genel istatistikler
        [HttpGet("statistics")]
        public async Task<IActionResult> GetStatistics()
        {
            var totalCustomers = await _context.Customers.CountAsync(c => c.IsActive);
            var totalOrders = await _context.Orders.CountAsync(o => o.IsActive);
            var totalProducts = await _context.Stocks.CountAsync(s => s.IsActive);
            var totalOrderDetails = await _context.OrderDetails.CountAsync(od => od.IsActive);
            var totalRevenue = await _context.Orders.Where(o => o.IsActive).SumAsync(o => o.TotalPrice);

            var statistics = new
            {
                TotalCustomers = totalCustomers,
                TotalOrders = totalOrders,
                TotalProducts = totalProducts,
                TotalOrderDetails = totalOrderDetails,
                TotalRevenue = totalRevenue,
                AverageOrderValue = totalOrders > 0 ? totalRevenue / totalOrders : 0
            };

            return Ok(statistics);
        }
    }
}

