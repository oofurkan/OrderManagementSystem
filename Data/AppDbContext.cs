using Microsoft.EntityFrameworkCore;
using OrderManagementSystem.Models;

namespace OrderManagementSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<CustomerAddress> CustomerAddresses { get; set; }
        public DbSet<Stock> Stocks { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Stock için unique barcode index
            modelBuilder.Entity<Stock>()
                .HasIndex(s => s.Barcode)
                .IsUnique();

            // CustomerAddress için foreign key relationship
            modelBuilder.Entity<CustomerAddress>()
                .HasOne(ca => ca.Customer)
                .WithMany(c => c.Addresses)
                .HasForeignKey(ca => ca.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            // Order için foreign key relationships
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Customer)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.DeliveryAddress)
                .WithMany()
                .HasForeignKey(o => o.DeliveryAddressId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.InvoiceAddress)
                .WithMany()
                .HasForeignKey(o => o.InvoiceAddressId)
                .OnDelete(DeleteBehavior.Restrict);

            // OrderDetail için foreign key relationships
            modelBuilder.Entity<OrderDetail>()
                .HasOne(od => od.Order)
                .WithMany(o => o.OrderDetails)
                .HasForeignKey(od => od.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderDetail>()
                .HasOne(od => od.Stock)
                .WithMany(s => s.OrderDetails)
                .HasForeignKey(od => od.StockId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Sample Customers
            var customers = new List<Customer>();
            for (int i = 1; i <= 20; i++)
            {
                customers.Add(new Customer
                {
                    CustomerId = i,
                    CustomerName = $"Müşteri {i}",
                    Email = $"musteri{i}@example.com",
                    Phone = $"555-{i:D4}",
                    IsActive = true
                });
            }
            modelBuilder.Entity<Customer>().HasData(customers);

            // Sample Customer Addresses
            var addresses = new List<CustomerAddress>();
            var cities = new[] { "İstanbul", "Ankara", "İzmir", "Bursa", "Antalya", "Adana", "Konya", "Gaziantep", "Şanlıurfa", "Kocaeli" };
            var addressTypes = new[] { "Invoice", "Delivery" };
            
            for (int i = 1; i <= 20; i++)
            {
                foreach (var addressType in addressTypes)
                {
                    addresses.Add(new CustomerAddress
                    {
                        AddressId = (i - 1) * 2 + (addressType == "Invoice" ? 1 : 2),
                        CustomerId = i,
                        Country = "Türkiye",
                        City = cities[(i - 1) % cities.Length],
                        Town = $"İlçe {i}",
                        Address = $"Örnek Mahallesi, {i}. Sokak No:{i}",
                        PostalCode = $"{i:D5}",
                        AddressType = addressType,
                        IsActive = true
                    });
                }
            }
            modelBuilder.Entity<CustomerAddress>().HasData(addresses);

            // Sample Stocks
            var stocks = new List<Stock>();
            var stockNames = new[] { "Laptop", "Mouse", "Klavye", "Monitör", "Kulaklık", "Webcam", "Hoparlör", "Tablet", "Telefon", "Kamera", "Yazıcı", "Tarayıcı", "Harddisk", "SSD", "RAM", "İşlemci", "Anakart", "Güç Kaynağı", "Kasa", "Soğutucu" };
            var units = new[] { "Adet", "Kg", "Litre", "Metre" };
            
            for (int i = 1; i <= 20; i++)
            {
                stocks.Add(new Stock
                {
                    StockId = i,
                    StockName = stockNames[(i - 1) % stockNames.Length],
                    Barcode = $"BC{i:D6}",
                    Unit = units[(i - 1) % units.Length],
                    Price = 100 + (i * 50),
                    Tax = 18,
                    IsActive = true
                });
            }
            modelBuilder.Entity<Stock>().HasData(stocks);

            // Sample Orders
            var orders = new List<Order>();
            for (int i = 1; i <= 20; i++)
            {
                orders.Add(new Order
                {
                    OrderId = i,
                    CustomerId = i,
                    OrderNo = $"ORD-2024-{i:D4}",
                    OrderDate = new DateTime(2024, 1, 1).AddDays(-i),
                    DeliveryAddressId = (i - 1) * 2 + 2, // Delivery address
                    InvoiceAddressId = (i - 1) * 2 + 1, // Invoice address
                    TotalPrice = 1000 + (i * 100),
                    IsActive = true
                });
            }
            modelBuilder.Entity<Order>().HasData(orders);

            // Sample Order Details
            var orderDetails = new List<OrderDetail>();
            for (int i = 1; i <= 20; i++)
            {
                for (int j = 1; j <= 3; j++) // Her siparişte 3 kalem
                {
                    var stockId = ((i - 1) * 3 + j - 1) % 20 + 1;
                    var amount = j;
                    var unitPrice = 100 + (stockId * 50);
                    var tax = 18;
                    var total = (unitPrice * amount) * (1 + tax / 100);

                    orderDetails.Add(new OrderDetail
                    {
                        OrderDetailId = (i - 1) * 3 + j,
                        OrderId = i,
                        StockId = stockId,
                        Amount = amount,
                        UnitPrice = unitPrice,
                        Tax = tax,
                        Total = total,
                        IsActive = true
                    });
                }
            }
            modelBuilder.Entity<OrderDetail>().HasData(orderDetails);
        }
    }
}