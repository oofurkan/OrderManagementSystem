using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OrderManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddCustomerAddress : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DeliveryAddressId",
                table: "Orders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "InvoiceAddressId",
                table: "Orders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "CustomerAddresses",
                columns: table => new
                {
                    AddressId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    Country = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    City = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Town = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PostalCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    AddressType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerAddresses", x => x.AddressId);
                    table.ForeignKey(
                        name: "FK_CustomerAddresses_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "CustomerAddresses",
                columns: new[] { "AddressId", "Address", "AddressType", "City", "Country", "CustomerId", "IsActive", "PostalCode", "Town" },
                values: new object[,]
                {
                    { 1, "Örnek Mahallesi, 1. Sokak No:1", "Invoice", "İstanbul", "Türkiye", 1, true, "00001", "İlçe 1" },
                    { 2, "Örnek Mahallesi, 1. Sokak No:1", "Delivery", "İstanbul", "Türkiye", 1, true, "00001", "İlçe 1" },
                    { 3, "Örnek Mahallesi, 2. Sokak No:2", "Invoice", "Ankara", "Türkiye", 2, true, "00002", "İlçe 2" },
                    { 4, "Örnek Mahallesi, 2. Sokak No:2", "Delivery", "Ankara", "Türkiye", 2, true, "00002", "İlçe 2" },
                    { 5, "Örnek Mahallesi, 3. Sokak No:3", "Invoice", "İzmir", "Türkiye", 3, true, "00003", "İlçe 3" },
                    { 6, "Örnek Mahallesi, 3. Sokak No:3", "Delivery", "İzmir", "Türkiye", 3, true, "00003", "İlçe 3" },
                    { 7, "Örnek Mahallesi, 4. Sokak No:4", "Invoice", "Bursa", "Türkiye", 4, true, "00004", "İlçe 4" },
                    { 8, "Örnek Mahallesi, 4. Sokak No:4", "Delivery", "Bursa", "Türkiye", 4, true, "00004", "İlçe 4" },
                    { 9, "Örnek Mahallesi, 5. Sokak No:5", "Invoice", "Antalya", "Türkiye", 5, true, "00005", "İlçe 5" },
                    { 10, "Örnek Mahallesi, 5. Sokak No:5", "Delivery", "Antalya", "Türkiye", 5, true, "00005", "İlçe 5" },
                    { 11, "Örnek Mahallesi, 6. Sokak No:6", "Invoice", "Adana", "Türkiye", 6, true, "00006", "İlçe 6" },
                    { 12, "Örnek Mahallesi, 6. Sokak No:6", "Delivery", "Adana", "Türkiye", 6, true, "00006", "İlçe 6" },
                    { 13, "Örnek Mahallesi, 7. Sokak No:7", "Invoice", "Konya", "Türkiye", 7, true, "00007", "İlçe 7" },
                    { 14, "Örnek Mahallesi, 7. Sokak No:7", "Delivery", "Konya", "Türkiye", 7, true, "00007", "İlçe 7" },
                    { 15, "Örnek Mahallesi, 8. Sokak No:8", "Invoice", "Gaziantep", "Türkiye", 8, true, "00008", "İlçe 8" },
                    { 16, "Örnek Mahallesi, 8. Sokak No:8", "Delivery", "Gaziantep", "Türkiye", 8, true, "00008", "İlçe 8" },
                    { 17, "Örnek Mahallesi, 9. Sokak No:9", "Invoice", "Şanlıurfa", "Türkiye", 9, true, "00009", "İlçe 9" },
                    { 18, "Örnek Mahallesi, 9. Sokak No:9", "Delivery", "Şanlıurfa", "Türkiye", 9, true, "00009", "İlçe 9" },
                    { 19, "Örnek Mahallesi, 10. Sokak No:10", "Invoice", "Kocaeli", "Türkiye", 10, true, "00010", "İlçe 10" },
                    { 20, "Örnek Mahallesi, 10. Sokak No:10", "Delivery", "Kocaeli", "Türkiye", 10, true, "00010", "İlçe 10" },
                    { 21, "Örnek Mahallesi, 11. Sokak No:11", "Invoice", "İstanbul", "Türkiye", 11, true, "00011", "İlçe 11" },
                    { 22, "Örnek Mahallesi, 11. Sokak No:11", "Delivery", "İstanbul", "Türkiye", 11, true, "00011", "İlçe 11" },
                    { 23, "Örnek Mahallesi, 12. Sokak No:12", "Invoice", "Ankara", "Türkiye", 12, true, "00012", "İlçe 12" },
                    { 24, "Örnek Mahallesi, 12. Sokak No:12", "Delivery", "Ankara", "Türkiye", 12, true, "00012", "İlçe 12" },
                    { 25, "Örnek Mahallesi, 13. Sokak No:13", "Invoice", "İzmir", "Türkiye", 13, true, "00013", "İlçe 13" },
                    { 26, "Örnek Mahallesi, 13. Sokak No:13", "Delivery", "İzmir", "Türkiye", 13, true, "00013", "İlçe 13" },
                    { 27, "Örnek Mahallesi, 14. Sokak No:14", "Invoice", "Bursa", "Türkiye", 14, true, "00014", "İlçe 14" },
                    { 28, "Örnek Mahallesi, 14. Sokak No:14", "Delivery", "Bursa", "Türkiye", 14, true, "00014", "İlçe 14" },
                    { 29, "Örnek Mahallesi, 15. Sokak No:15", "Invoice", "Antalya", "Türkiye", 15, true, "00015", "İlçe 15" },
                    { 30, "Örnek Mahallesi, 15. Sokak No:15", "Delivery", "Antalya", "Türkiye", 15, true, "00015", "İlçe 15" },
                    { 31, "Örnek Mahallesi, 16. Sokak No:16", "Invoice", "Adana", "Türkiye", 16, true, "00016", "İlçe 16" },
                    { 32, "Örnek Mahallesi, 16. Sokak No:16", "Delivery", "Adana", "Türkiye", 16, true, "00016", "İlçe 16" },
                    { 33, "Örnek Mahallesi, 17. Sokak No:17", "Invoice", "Konya", "Türkiye", 17, true, "00017", "İlçe 17" },
                    { 34, "Örnek Mahallesi, 17. Sokak No:17", "Delivery", "Konya", "Türkiye", 17, true, "00017", "İlçe 17" },
                    { 35, "Örnek Mahallesi, 18. Sokak No:18", "Invoice", "Gaziantep", "Türkiye", 18, true, "00018", "İlçe 18" },
                    { 36, "Örnek Mahallesi, 18. Sokak No:18", "Delivery", "Gaziantep", "Türkiye", 18, true, "00018", "İlçe 18" },
                    { 37, "Örnek Mahallesi, 19. Sokak No:19", "Invoice", "Şanlıurfa", "Türkiye", 19, true, "00019", "İlçe 19" },
                    { 38, "Örnek Mahallesi, 19. Sokak No:19", "Delivery", "Şanlıurfa", "Türkiye", 19, true, "00019", "İlçe 19" },
                    { 39, "Örnek Mahallesi, 20. Sokak No:20", "Invoice", "Kocaeli", "Türkiye", 20, true, "00020", "İlçe 20" },
                    { 40, "Örnek Mahallesi, 20. Sokak No:20", "Delivery", "Kocaeli", "Türkiye", 20, true, "00020", "İlçe 20" }
                });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 1,
                columns: new[] { "DeliveryAddressId", "InvoiceAddressId" },
                values: new object[] { 2, 1 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 2,
                columns: new[] { "DeliveryAddressId", "InvoiceAddressId" },
                values: new object[] { 4, 3 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 3,
                columns: new[] { "DeliveryAddressId", "InvoiceAddressId" },
                values: new object[] { 6, 5 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 4,
                columns: new[] { "DeliveryAddressId", "InvoiceAddressId" },
                values: new object[] { 8, 7 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 5,
                columns: new[] { "DeliveryAddressId", "InvoiceAddressId" },
                values: new object[] { 10, 9 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 6,
                columns: new[] { "DeliveryAddressId", "InvoiceAddressId" },
                values: new object[] { 12, 11 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 7,
                columns: new[] { "DeliveryAddressId", "InvoiceAddressId" },
                values: new object[] { 14, 13 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 8,
                columns: new[] { "DeliveryAddressId", "InvoiceAddressId" },
                values: new object[] { 16, 15 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 9,
                columns: new[] { "DeliveryAddressId", "InvoiceAddressId" },
                values: new object[] { 18, 17 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 10,
                columns: new[] { "DeliveryAddressId", "InvoiceAddressId" },
                values: new object[] { 20, 19 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 11,
                columns: new[] { "DeliveryAddressId", "InvoiceAddressId" },
                values: new object[] { 22, 21 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 12,
                columns: new[] { "DeliveryAddressId", "InvoiceAddressId" },
                values: new object[] { 24, 23 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 13,
                columns: new[] { "DeliveryAddressId", "InvoiceAddressId" },
                values: new object[] { 26, 25 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 14,
                columns: new[] { "DeliveryAddressId", "InvoiceAddressId" },
                values: new object[] { 28, 27 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 15,
                columns: new[] { "DeliveryAddressId", "InvoiceAddressId" },
                values: new object[] { 30, 29 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 16,
                columns: new[] { "DeliveryAddressId", "InvoiceAddressId" },
                values: new object[] { 32, 31 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 17,
                columns: new[] { "DeliveryAddressId", "InvoiceAddressId" },
                values: new object[] { 34, 33 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 18,
                columns: new[] { "DeliveryAddressId", "InvoiceAddressId" },
                values: new object[] { 36, 35 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 19,
                columns: new[] { "DeliveryAddressId", "InvoiceAddressId" },
                values: new object[] { 38, 37 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 20,
                columns: new[] { "DeliveryAddressId", "InvoiceAddressId" },
                values: new object[] { 40, 39 });

            migrationBuilder.CreateIndex(
                name: "IX_Orders_DeliveryAddressId",
                table: "Orders",
                column: "DeliveryAddressId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_InvoiceAddressId",
                table: "Orders",
                column: "InvoiceAddressId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerAddresses_CustomerId",
                table: "CustomerAddresses",
                column: "CustomerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_CustomerAddresses_DeliveryAddressId",
                table: "Orders",
                column: "DeliveryAddressId",
                principalTable: "CustomerAddresses",
                principalColumn: "AddressId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_CustomerAddresses_InvoiceAddressId",
                table: "Orders",
                column: "InvoiceAddressId",
                principalTable: "CustomerAddresses",
                principalColumn: "AddressId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_CustomerAddresses_DeliveryAddressId",
                table: "Orders");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_CustomerAddresses_InvoiceAddressId",
                table: "Orders");

            migrationBuilder.DropTable(
                name: "CustomerAddresses");

            migrationBuilder.DropIndex(
                name: "IX_Orders_DeliveryAddressId",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_Orders_InvoiceAddressId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "DeliveryAddressId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "InvoiceAddressId",
                table: "Orders");
        }
    }
}
