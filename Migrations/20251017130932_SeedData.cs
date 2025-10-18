using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OrderManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "CustomerName", "Email", "IsActive", "Phone" },
                values: new object[,]
                {
                    { 1, "Müşteri 1", "musteri1@example.com", true, "555-0001" },
                    { 2, "Müşteri 2", "musteri2@example.com", true, "555-0002" },
                    { 3, "Müşteri 3", "musteri3@example.com", true, "555-0003" },
                    { 4, "Müşteri 4", "musteri4@example.com", true, "555-0004" },
                    { 5, "Müşteri 5", "musteri5@example.com", true, "555-0005" },
                    { 6, "Müşteri 6", "musteri6@example.com", true, "555-0006" },
                    { 7, "Müşteri 7", "musteri7@example.com", true, "555-0007" },
                    { 8, "Müşteri 8", "musteri8@example.com", true, "555-0008" },
                    { 9, "Müşteri 9", "musteri9@example.com", true, "555-0009" },
                    { 10, "Müşteri 10", "musteri10@example.com", true, "555-0010" },
                    { 11, "Müşteri 11", "musteri11@example.com", true, "555-0011" },
                    { 12, "Müşteri 12", "musteri12@example.com", true, "555-0012" },
                    { 13, "Müşteri 13", "musteri13@example.com", true, "555-0013" },
                    { 14, "Müşteri 14", "musteri14@example.com", true, "555-0014" },
                    { 15, "Müşteri 15", "musteri15@example.com", true, "555-0015" },
                    { 16, "Müşteri 16", "musteri16@example.com", true, "555-0016" },
                    { 17, "Müşteri 17", "musteri17@example.com", true, "555-0017" },
                    { 18, "Müşteri 18", "musteri18@example.com", true, "555-0018" },
                    { 19, "Müşteri 19", "musteri19@example.com", true, "555-0019" },
                    { 20, "Müşteri 20", "musteri20@example.com", true, "555-0020" }
                });

            migrationBuilder.InsertData(
                table: "Stocks",
                columns: new[] { "StockId", "Barcode", "IsActive", "Price", "StockName", "Tax", "Unit" },
                values: new object[,]
                {
                    { 1, "BC000001", true, 150m, "Laptop", 18m, "Adet" },
                    { 2, "BC000002", true, 200m, "Mouse", 18m, "Kg" },
                    { 3, "BC000003", true, 250m, "Klavye", 18m, "Litre" },
                    { 4, "BC000004", true, 300m, "Monitör", 18m, "Metre" },
                    { 5, "BC000005", true, 350m, "Kulaklık", 18m, "Adet" },
                    { 6, "BC000006", true, 400m, "Webcam", 18m, "Kg" },
                    { 7, "BC000007", true, 450m, "Hoparlör", 18m, "Litre" },
                    { 8, "BC000008", true, 500m, "Tablet", 18m, "Metre" },
                    { 9, "BC000009", true, 550m, "Telefon", 18m, "Adet" },
                    { 10, "BC000010", true, 600m, "Kamera", 18m, "Kg" },
                    { 11, "BC000011", true, 650m, "Yazıcı", 18m, "Litre" },
                    { 12, "BC000012", true, 700m, "Tarayıcı", 18m, "Metre" },
                    { 13, "BC000013", true, 750m, "Harddisk", 18m, "Adet" },
                    { 14, "BC000014", true, 800m, "SSD", 18m, "Kg" },
                    { 15, "BC000015", true, 850m, "RAM", 18m, "Litre" },
                    { 16, "BC000016", true, 900m, "İşlemci", 18m, "Metre" },
                    { 17, "BC000017", true, 950m, "Anakart", 18m, "Adet" },
                    { 18, "BC000018", true, 1000m, "Güç Kaynağı", 18m, "Kg" },
                    { 19, "BC000019", true, 1050m, "Kasa", 18m, "Litre" },
                    { 20, "BC000020", true, 1100m, "Soğutucu", 18m, "Metre" }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CustomerId", "IsActive", "OrderDate", "OrderNo", "TotalPrice" },
                values: new object[,]
                {
                    { 1, 1, true, new DateTime(2023, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "ORD-2024-0001", 1100m },
                    { 2, 2, true, new DateTime(2023, 12, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "ORD-2024-0002", 1200m },
                    { 3, 3, true, new DateTime(2023, 12, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "ORD-2024-0003", 1300m },
                    { 4, 4, true, new DateTime(2023, 12, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "ORD-2024-0004", 1400m },
                    { 5, 5, true, new DateTime(2023, 12, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "ORD-2024-0005", 1500m },
                    { 6, 6, true, new DateTime(2023, 12, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "ORD-2024-0006", 1600m },
                    { 7, 7, true, new DateTime(2023, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "ORD-2024-0007", 1700m },
                    { 8, 8, true, new DateTime(2023, 12, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "ORD-2024-0008", 1800m },
                    { 9, 9, true, new DateTime(2023, 12, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "ORD-2024-0009", 1900m },
                    { 10, 10, true, new DateTime(2023, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "ORD-2024-0010", 2000m },
                    { 11, 11, true, new DateTime(2023, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "ORD-2024-0011", 2100m },
                    { 12, 12, true, new DateTime(2023, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "ORD-2024-0012", 2200m },
                    { 13, 13, true, new DateTime(2023, 12, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "ORD-2024-0013", 2300m },
                    { 14, 14, true, new DateTime(2023, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "ORD-2024-0014", 2400m },
                    { 15, 15, true, new DateTime(2023, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "ORD-2024-0015", 2500m },
                    { 16, 16, true, new DateTime(2023, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "ORD-2024-0016", 2600m },
                    { 17, 17, true, new DateTime(2023, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "ORD-2024-0017", 2700m },
                    { 18, 18, true, new DateTime(2023, 12, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "ORD-2024-0018", 2800m },
                    { 19, 19, true, new DateTime(2023, 12, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "ORD-2024-0019", 2900m },
                    { 20, 20, true, new DateTime(2023, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "ORD-2024-0020", 3000m }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "Amount", "IsActive", "OrderId", "StockId", "Tax", "Total", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 1, true, 1, 1, 18m, 150m, 150m },
                    { 2, 2, true, 1, 2, 18m, 400m, 200m },
                    { 3, 3, true, 1, 3, 18m, 750m, 250m },
                    { 4, 1, true, 2, 4, 18m, 300m, 300m },
                    { 5, 2, true, 2, 5, 18m, 700m, 350m },
                    { 6, 3, true, 2, 6, 18m, 1200m, 400m },
                    { 7, 1, true, 3, 7, 18m, 450m, 450m },
                    { 8, 2, true, 3, 8, 18m, 1000m, 500m },
                    { 9, 3, true, 3, 9, 18m, 1650m, 550m },
                    { 10, 1, true, 4, 10, 18m, 600m, 600m },
                    { 11, 2, true, 4, 11, 18m, 1300m, 650m },
                    { 12, 3, true, 4, 12, 18m, 2100m, 700m },
                    { 13, 1, true, 5, 13, 18m, 750m, 750m },
                    { 14, 2, true, 5, 14, 18m, 1600m, 800m },
                    { 15, 3, true, 5, 15, 18m, 2550m, 850m },
                    { 16, 1, true, 6, 16, 18m, 900m, 900m },
                    { 17, 2, true, 6, 17, 18m, 1900m, 950m },
                    { 18, 3, true, 6, 18, 18m, 3000m, 1000m },
                    { 19, 1, true, 7, 19, 18m, 1050m, 1050m },
                    { 20, 2, true, 7, 20, 18m, 2200m, 1100m },
                    { 21, 3, true, 7, 1, 18m, 450m, 150m },
                    { 22, 1, true, 8, 2, 18m, 200m, 200m },
                    { 23, 2, true, 8, 3, 18m, 500m, 250m },
                    { 24, 3, true, 8, 4, 18m, 900m, 300m },
                    { 25, 1, true, 9, 5, 18m, 350m, 350m },
                    { 26, 2, true, 9, 6, 18m, 800m, 400m },
                    { 27, 3, true, 9, 7, 18m, 1350m, 450m },
                    { 28, 1, true, 10, 8, 18m, 500m, 500m },
                    { 29, 2, true, 10, 9, 18m, 1100m, 550m },
                    { 30, 3, true, 10, 10, 18m, 1800m, 600m },
                    { 31, 1, true, 11, 11, 18m, 650m, 650m },
                    { 32, 2, true, 11, 12, 18m, 1400m, 700m },
                    { 33, 3, true, 11, 13, 18m, 2250m, 750m },
                    { 34, 1, true, 12, 14, 18m, 800m, 800m },
                    { 35, 2, true, 12, 15, 18m, 1700m, 850m },
                    { 36, 3, true, 12, 16, 18m, 2700m, 900m },
                    { 37, 1, true, 13, 17, 18m, 950m, 950m },
                    { 38, 2, true, 13, 18, 18m, 2000m, 1000m },
                    { 39, 3, true, 13, 19, 18m, 3150m, 1050m },
                    { 40, 1, true, 14, 20, 18m, 1100m, 1100m },
                    { 41, 2, true, 14, 1, 18m, 300m, 150m },
                    { 42, 3, true, 14, 2, 18m, 600m, 200m },
                    { 43, 1, true, 15, 3, 18m, 250m, 250m },
                    { 44, 2, true, 15, 4, 18m, 600m, 300m },
                    { 45, 3, true, 15, 5, 18m, 1050m, 350m },
                    { 46, 1, true, 16, 6, 18m, 400m, 400m },
                    { 47, 2, true, 16, 7, 18m, 900m, 450m },
                    { 48, 3, true, 16, 8, 18m, 1500m, 500m },
                    { 49, 1, true, 17, 9, 18m, 550m, 550m },
                    { 50, 2, true, 17, 10, 18m, 1200m, 600m },
                    { 51, 3, true, 17, 11, 18m, 1950m, 650m },
                    { 52, 1, true, 18, 12, 18m, 700m, 700m },
                    { 53, 2, true, 18, 13, 18m, 1500m, 750m },
                    { 54, 3, true, 18, 14, 18m, 2400m, 800m },
                    { 55, 1, true, 19, 15, 18m, 850m, 850m },
                    { 56, 2, true, 19, 16, 18m, 1800m, 900m },
                    { 57, 3, true, 19, 17, 18m, 2850m, 950m },
                    { 58, 1, true, 20, 18, 18m, 1000m, 1000m },
                    { 59, 2, true, 20, 19, 18m, 2100m, 1050m },
                    { 60, 3, true, 20, 20, 18m, 3300m, 1100m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Stocks",
                keyColumn: "StockId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Stocks",
                keyColumn: "StockId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Stocks",
                keyColumn: "StockId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Stocks",
                keyColumn: "StockId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Stocks",
                keyColumn: "StockId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Stocks",
                keyColumn: "StockId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Stocks",
                keyColumn: "StockId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Stocks",
                keyColumn: "StockId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Stocks",
                keyColumn: "StockId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Stocks",
                keyColumn: "StockId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Stocks",
                keyColumn: "StockId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Stocks",
                keyColumn: "StockId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Stocks",
                keyColumn: "StockId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Stocks",
                keyColumn: "StockId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Stocks",
                keyColumn: "StockId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Stocks",
                keyColumn: "StockId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Stocks",
                keyColumn: "StockId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Stocks",
                keyColumn: "StockId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Stocks",
                keyColumn: "StockId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Stocks",
                keyColumn: "StockId",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 20);
        }
    }
}
