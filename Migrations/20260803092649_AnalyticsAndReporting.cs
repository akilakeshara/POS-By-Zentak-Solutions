using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PosApp.Migrations
{
    /// <inheritdoc />
    public partial class AnalyticsAndReporting : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    PhoneNumber = table.Column<string>(type: "TEXT", nullable: false),
                    LoyaltyPoints = table.Column<decimal>(type: "TEXT", nullable: false),
                    CustomerType = table.Column<string>(type: "TEXT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Suppliers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    ContactNumber = table.Column<string>(type: "TEXT", nullable: true),
                    Email = table.Column<string>(type: "TEXT", nullable: true),
                    Address = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Suppliers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Taxes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    RatePercentage = table.Column<decimal>(type: "TEXT", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Taxes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Username = table.Column<string>(type: "TEXT", nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", nullable: false),
                    Role = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Barcode = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: true),
                    Price = table.Column<decimal>(type: "TEXT", nullable: false),
                    WholesalePrice = table.Column<decimal>(type: "TEXT", nullable: false),
                    CostPrice = table.Column<decimal>(type: "TEXT", nullable: false),
                    StockQuantity = table.Column<decimal>(type: "TEXT", nullable: false),
                    UnitOfMeasure = table.Column<string>(type: "TEXT", nullable: false),
                    IsTaxInclusive = table.Column<bool>(type: "INTEGER", nullable: false),
                    ImagePath = table.Column<string>(type: "TEXT", nullable: true),
                    CategoryId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseOrders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    OrderDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    SupplierId = table.Column<int>(type: "INTEGER", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "TEXT", nullable: false),
                    Status = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseOrders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PurchaseOrders_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Suppliers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    OrderDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UserId = table.Column<int>(type: "INTEGER", nullable: true),
                    TotalAmount = table.Column<decimal>(type: "TEXT", nullable: false),
                    TotalTaxAmount = table.Column<decimal>(type: "TEXT", nullable: false),
                    DiscountAmount = table.Column<decimal>(type: "TEXT", nullable: false),
                    PaymentMethod = table.Column<string>(type: "TEXT", nullable: false),
                    CashAmount = table.Column<decimal>(type: "TEXT", nullable: false),
                    CardAmount = table.Column<decimal>(type: "TEXT", nullable: false),
                    Status = table.Column<string>(type: "TEXT", nullable: false),
                    CustomerId = table.Column<int>(type: "INTEGER", nullable: true),
                    LoyaltyPointsEarned = table.Column<decimal>(type: "TEXT", nullable: false),
                    LoyaltyPointsUsed = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Shifts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<int>(type: "INTEGER", nullable: false),
                    StartTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                    EndTime = table.Column<DateTime>(type: "TEXT", nullable: true),
                    OpeningFloat = table.Column<decimal>(type: "TEXT", nullable: false),
                    ExpectedCashAmount = table.Column<decimal>(type: "TEXT", nullable: false),
                    ActualCashAmount = table.Column<decimal>(type: "TEXT", nullable: false),
                    Status = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Shifts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Shifts_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductBatches",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ProductId = table.Column<int>(type: "INTEGER", nullable: false),
                    BatchNumber = table.Column<string>(type: "TEXT", nullable: false),
                    ExpiryDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Quantity = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductBatches", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductBatches_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductTaxes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ProductId = table.Column<int>(type: "INTEGER", nullable: false),
                    TaxId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductTaxes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductTaxes_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductTaxes_Taxes_TaxId",
                        column: x => x.TaxId,
                        principalTable: "Taxes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Promotions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Type = table.Column<string>(type: "TEXT", nullable: false),
                    ProductId = table.Column<int>(type: "INTEGER", nullable: true),
                    BuyQuantity = table.Column<decimal>(type: "TEXT", nullable: false),
                    GetQuantity = table.Column<decimal>(type: "TEXT", nullable: false),
                    DiscountValue = table.Column<decimal>(type: "TEXT", nullable: false),
                    StartDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                    EndDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Promotions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Promotions_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PurchaseOrderItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PurchaseOrderId = table.Column<int>(type: "INTEGER", nullable: false),
                    ProductId = table.Column<int>(type: "INTEGER", nullable: false),
                    Quantity = table.Column<decimal>(type: "TEXT", nullable: false),
                    CostPrice = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseOrderItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PurchaseOrderItems_PurchaseOrders_PurchaseOrderId",
                        column: x => x.PurchaseOrderId,
                        principalTable: "PurchaseOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    OrderId = table.Column<int>(type: "INTEGER", nullable: false),
                    ProductId = table.Column<int>(type: "INTEGER", nullable: false),
                    Quantity = table.Column<decimal>(type: "TEXT", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "TEXT", nullable: false),
                    TaxAmount = table.Column<decimal>(type: "TEXT", nullable: false),
                    UnitCost = table.Column<decimal>(type: "TEXT", nullable: false),
                    DiscountAmount = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderItems_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReturnOrders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ReturnDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    OriginalOrderId = table.Column<int>(type: "INTEGER", nullable: false),
                    TotalRefundAmount = table.Column<decimal>(type: "TEXT", nullable: false),
                    Reason = table.Column<string>(type: "TEXT", nullable: false),
                    ProcessedByUserId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReturnOrders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReturnOrders_Orders_OriginalOrderId",
                        column: x => x.OriginalOrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CashTransactions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ShiftId = table.Column<int>(type: "INTEGER", nullable: false),
                    Type = table.Column<string>(type: "TEXT", nullable: false),
                    Amount = table.Column<decimal>(type: "TEXT", nullable: false),
                    Reason = table.Column<string>(type: "TEXT", nullable: false),
                    Timestamp = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CashTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CashTransactions_Shifts_ShiftId",
                        column: x => x.ShiftId,
                        principalTable: "Shifts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReturnOrderItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ReturnOrderId = table.Column<int>(type: "INTEGER", nullable: false),
                    ProductId = table.Column<int>(type: "INTEGER", nullable: false),
                    QuantityReturned = table.Column<decimal>(type: "TEXT", nullable: false),
                    RefundAmount = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReturnOrderItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReturnOrderItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReturnOrderItems_ReturnOrders_ReturnOrderId",
                        column: x => x.ReturnOrderId,
                        principalTable: "ReturnOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "සහල් සහ ධාන්‍ය", "Rice & Grains" },
                    { 2, "කුළුබඩු", "Spices & Condiments" },
                    { 3, "කිරි සහ බිත්තර", "Dairy & Eggs" },
                    { 4, "බිස්කට් සහ කෙටි කෑම", "Snacks & Biscuits" },
                    { 5, "බීම වර්ග", "Beverages" },
                    { 6, "පුද්ගලික සත්කාර", "Personal Care" },
                    { 7, "ගෘහස්ථ ද්‍රව්‍ය", "Household & Cleaning" },
                    { 8, "එළවළු සහ පලතුරු", "Vegetables & Fruits" },
                    { 9, "ටින් කෑම", "Canned & Packaged" },
                    { 10, "බේකරි නිෂ්පාදන", "Bakery" }
                });

            migrationBuilder.InsertData(
                table: "Taxes",
                columns: new[] { "Id", "IsActive", "Name", "RatePercentage" },
                values: new object[,]
                {
                    { 1, true, "VAT", 18m },
                    { 2, true, "SSCL", 2.5m }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "PasswordHash", "Role", "Username" },
                values: new object[] { 1, "admin123", "Admin", "admin" });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Barcode", "CategoryId", "CostPrice", "Description", "ImagePath", "IsTaxInclusive", "Name", "Price", "StockQuantity", "UnitOfMeasure", "WholesalePrice" },
                values: new object[,]
                {
                    { 1, "1001", 1, 805.0m, null, null, true, "Keells Samba 5kg", 1150m, 100m, "Pcs", 1035.0m },
                    { 2, "1002", 1, 735.0m, null, null, true, "Araliya Nadu 5kg", 1050m, 100m, "Pcs", 945.0m },
                    { 3, "1003", 1, 1015.0m, null, null, true, "Nipuna Keeri Samba 5kg", 1450m, 100m, "Pcs", 1305.0m },
                    { 4, "1004", 1, 665.0m, null, null, true, "Crysbro Red Kekulu 5kg", 950m, 100m, "Pcs", 855.0m },
                    { 5, "1005", 1, 133.0m, null, null, true, "White Kekulu 1kg (Loose)", 190m, 100m, "Pcs", 171.0m },
                    { 6, "1006", 1, 455.0m, null, null, true, "Basmati Rice 1kg", 650m, 100m, "Pcs", 585.0m },
                    { 7, "1007", 1, 196.0m, null, null, true, "Kurakkan Flour 400g", 280m, 100m, "Pcs", 252.0m },
                    { 8, "1008", 1, 154.0m, null, null, true, "Prima Wheat Flour 1kg", 220m, 100m, "Pcs", 198.0m },
                    { 9, "1009", 1, 315.0m, null, null, true, "Mung Beans 500g", 450m, 100m, "Pcs", 405.0m },
                    { 10, "1010", 1, 266.0m, null, null, true, "Cowpea 500g", 380m, 100m, "Pcs", 342.0m },
                    { 11, "1011", 1, 224.0m, null, null, true, "Dhal (Lentils) 1kg", 320m, 100m, "Pcs", 288.0m },
                    { 12, "1012", 1, 245.0m, null, null, true, "Chickpeas (Kadala) 500g", 350m, 100m, "Pcs", 315.0m },
                    { 13, "1013", 1, 105.0m, null, null, true, "Sago (Saw) 250g", 150m, 100m, "Pcs", 135.0m },
                    { 14, "1014", 1, 385.0m, null, null, true, "Oats 400g", 550m, 100m, "Pcs", 495.0m },
                    { 15, "1015", 1, 56.0m, null, null, true, "Corn Flour 100g", 80m, 100m, "Pcs", 72.0m },
                    { 16, "1016", 2, 126.0m, null, null, true, "Wijaya Chilli Powder 100g", 180m, 100m, "Pcs", 162.0m },
                    { 17, "1017", 2, 105.0m, null, null, true, "Wijaya Curry Powder 100g", 150m, 100m, "Pcs", 135.0m },
                    { 18, "1018", 2, 112.0m, null, null, true, "Wijaya Roasted Curry Powder 100g", 160m, 100m, "Pcs", 144.0m },
                    { 19, "1019", 2, 56.0m, null, null, true, "Turmeric Powder (Kaha) 50g", 80m, 100m, "Pcs", 72.0m },
                    { 20, "1020", 2, 84.0m, null, null, true, "Pepper Powder (Gammiris) 50g", 120m, 100m, "Pcs", 108.0m },
                    { 21, "1021", 2, 42.0m, null, null, true, "Mustard Seeds (Aba) 50g", 60m, 100m, "Pcs", 54.0m },
                    { 22, "1022", 2, 63.0m, null, null, true, "Cumin Seeds (Suduru) 50g", 90m, 100m, "Pcs", 81.0m },
                    { 23, "1023", 2, 98.0m, null, null, true, "Coriander Powder (Kottamalli) 100g", 140m, 100m, "Pcs", 126.0m },
                    { 24, "1024", 2, 105.0m, null, null, true, "Cinnamon Sticks (Kurundu) 50g", 150m, 100m, "Pcs", 135.0m },
                    { 25, "1025", 2, 175.0m, null, null, true, "Cardamom (Enasal) 20g", 250m, 100m, "Pcs", 225.0m },
                    { 26, "1026", 2, 140.0m, null, null, true, "Cloves (Karabu Nati) 20g", 200m, 100m, "Pcs", 180.0m },
                    { 27, "1027", 2, 49.0m, null, null, true, "Salt Packet 400g", 70m, 100m, "Pcs", 63.0m },
                    { 28, "1028", 2, 217.0m, null, null, true, "Maliban Sugar 1kg", 310m, 100m, "Pcs", 279.0m },
                    { 29, "1029", 2, 294.0m, null, null, true, "MD Tomato Sauce 400g", 420m, 100m, "Pcs", 378.0m },
                    { 30, "1030", 2, 315.0m, null, null, true, "Maggi Chilli Sauce 400g", 450m, 100m, "Pcs", 405.0m },
                    { 31, "1031", 2, 42.0m, null, null, true, "Knorr Chicken Cubes (2s)", 60m, 100m, "Pcs", 54.0m },
                    { 32, "1032", 2, 49.0m, null, null, true, "Knorr Maldive Fish Cubes (2s)", 70m, 100m, "Pcs", 63.0m },
                    { 33, "1033", 2, 175.0m, null, null, true, "Soya Sauce 200ml", 250m, 100m, "Pcs", 225.0m },
                    { 34, "1034", 2, 126.0m, null, null, true, "Vinegar 350ml", 180m, 100m, "Pcs", 162.0m },
                    { 35, "1035", 2, 385.0m, null, null, true, "Marmite 100g", 550m, 100m, "Pcs", 495.0m },
                    { 36, "1036", 3, 784.0m, null, null, true, "Highland Milk Powder 400g", 1120m, 100m, "Pcs", 1008.0m },
                    { 37, "1037", 3, 805.0m, null, null, true, "Raththi Milk Powder 400g", 1150m, 100m, "Pcs", 1035.0m },
                    { 38, "1038", 3, 840.0m, null, null, true, "Anchor Milk Powder 400g", 1200m, 100m, "Pcs", 1080.0m },
                    { 39, "1039", 3, 770.0m, null, null, true, "Pelwatte Milk Powder 400g", 1100m, 100m, "Pcs", 990.0m },
                    { 40, "1040", 3, 315.0m, null, null, true, "Highland Fresh Milk 1L", 450m, 100m, "Pcs", 405.0m },
                    { 41, "1041", 3, 336.0m, null, null, true, "Kotmale Fresh Milk 1L", 480m, 100m, "Pcs", 432.0m },
                    { 42, "1042", 3, 49.0m, null, null, true, "Highland Yoghurt 80g", 70m, 100m, "Pcs", 63.0m },
                    { 43, "1043", 3, 52.5m, null, null, true, "Kotmale Yoghurt 80g", 75m, 100m, "Pcs", 67.5m },
                    { 44, "1044", 3, 49.0m, null, null, true, "Newdale Yoghurt 80g", 70m, 100m, "Pcs", 63.0m },
                    { 45, "1045", 3, 315.0m, null, null, true, "Astra Margarine 250g", 450m, 100m, "Pcs", 405.0m },
                    { 46, "1046", 3, 301.0m, null, null, true, "Meadow Lea Margarine 250g", 430m, 100m, "Pcs", 387.0m },
                    { 47, "1047", 3, 595.0m, null, null, true, "Happy Cow Cheese (8 Portions)", 850m, 100m, "Pcs", 765.0m },
                    { 48, "1048", 3, 525.0m, null, null, true, "Kotmale Cheese Wedges", 750m, 100m, "Pcs", 675.0m },
                    { 49, "1049", 3, 455.0m, null, null, true, "Brown Eggs (10 Pack)", 650m, 100m, "Pcs", 585.0m },
                    { 50, "1050", 3, 420.0m, null, null, true, "White Eggs (10 Pack)", 600m, 100m, "Pcs", 540.0m },
                    { 51, "1051", 4, 126.0m, null, null, true, "Maliban Lemon Puff 200g", 180m, 100m, "Pcs", 162.0m },
                    { 52, "1052", 4, 112.0m, null, null, true, "Munchee Super Cream Cracker 190g", 160m, 100m, "Pcs", 144.0m },
                    { 53, "1053", 4, 56.0m, null, null, true, "Maliban Marie 80g", 80m, 100m, "Pcs", 72.0m },
                    { 54, "1054", 4, 175.0m, null, null, true, "Munchee Hawaiian Cookie 200g", 250m, 100m, "Pcs", 225.0m },
                    { 55, "1055", 4, 84.0m, null, null, true, "Munchee Chocolate Biscuit 100g", 120m, 100m, "Pcs", 108.0m },
                    { 56, "1056", 4, 175.0m, null, null, true, "Maliban Gold Marie 300g", 250m, 100m, "Pcs", 225.0m },
                    { 57, "1057", 4, 49.0m, null, null, true, "Munchee Tikiri Marie 80g", 70m, 100m, "Pcs", 63.0m },
                    { 58, "1058", 4, 35.0m, null, null, true, "Maliban Kome 40g", 50m, 100m, "Pcs", 45.0m },
                    { 59, "1059", 4, 105.0m, null, null, true, "Ritzbury Chocolate 50g", 150m, 100m, "Pcs", 135.0m },
                    { 60, "1060", 4, 98.0m, null, null, true, "Kandos Chocolate 50g", 140m, 100m, "Pcs", 126.0m },
                    { 61, "1061", 4, 56.0m, null, null, true, "Ritzbury Pebbles 40g", 80m, 100m, "Pcs", 72.0m },
                    { 62, "1062", 4, 42.0m, null, null, true, "Tipper (Onion) 50g", 60m, 100m, "Pcs", 54.0m },
                    { 63, "1063", 4, 42.0m, null, null, true, "Tipper (Chilli) 50g", 60m, 100m, "Pcs", 54.0m },
                    { 64, "1064", 4, 84.0m, null, null, true, "Cassava Chips 100g", 120m, 100m, "Pcs", 108.0m },
                    { 65, "1065", 4, 175.0m, null, null, true, "Mixture (Murukku) 200g", 250m, 100m, "Pcs", 225.0m },
                    { 66, "1066", 4, 49.0m, null, null, true, "Sunquick Jelly 40g", 70m, 100m, "Pcs", 63.0m },
                    { 67, "1067", 4, 105.0m, null, null, true, "Kist Jelly 100g", 150m, 100m, "Pcs", 135.0m },
                    { 68, "1068", 4, 70.0m, null, null, true, "Mentos Roll", 100m, 100m, "Pcs", 90.0m },
                    { 69, "1069", 4, 21.0m, null, null, true, "Chupa Chups Lollypop", 30m, 100m, "Pcs", 27.0m },
                    { 70, "1070", 4, 84.0m, null, null, true, "Tiktak 18g", 120m, 100m, "Pcs", 108.0m },
                    { 71, "1071", 5, 315.0m, null, null, true, "Dilmah Tea Box 200g", 450m, 100m, "Pcs", 405.0m },
                    { 72, "1072", 5, 294.0m, null, null, true, "Lipton Ceylonta 200g", 420m, 100m, "Pcs", 378.0m },
                    { 73, "1073", 5, 301.0m, null, null, true, "Watawala Tea 200g", 430m, 100m, "Pcs", 387.0m },
                    { 74, "1074", 5, 126.0m, null, null, true, "BOPF Loose Tea 100g", 180m, 100m, "Pcs", 162.0m },
                    { 75, "1075", 5, 525.0m, null, null, true, "Nescafe Classic 50g", 750m, 100m, "Pcs", 675.0m },
                    { 76, "1076", 5, 665.0m, null, null, true, "Milo Powder 400g", 950m, 100m, "Pcs", 855.0m },
                    { 77, "1077", 5, 595.0m, null, null, true, "Nestomalt 400g", 850m, 100m, "Pcs", 765.0m },
                    { 78, "1078", 5, 560.0m, null, null, true, "Viva 400g", 800m, 100m, "Pcs", 720.0m },
                    { 79, "1079", 5, 336.0m, null, null, true, "Coca Cola 1.5L", 480m, 100m, "Pcs", 432.0m },
                    { 80, "1080", 5, 336.0m, null, null, true, "Sprite 1.5L", 480m, 100m, "Pcs", 432.0m },
                    { 81, "1081", 5, 315.0m, null, null, true, "EGB (Elephant House) 1.5L", 450m, 100m, "Pcs", 405.0m },
                    { 82, "1082", 5, 315.0m, null, null, true, "Cream Soda (Elephant House) 1.5L", 450m, 100m, "Pcs", 405.0m },
                    { 83, "1083", 5, 665.0m, null, null, true, "Sunquick Orange 330ml", 950m, 100m, "Pcs", 855.0m },
                    { 84, "1084", 5, 385.0m, null, null, true, "Kist Nectar 1L", 550m, 100m, "Pcs", 495.0m },
                    { 85, "1085", 5, 84.0m, null, null, true, "Highland Chocolate Milk 200ml", 120m, 100m, "Pcs", 108.0m },
                    { 86, "1086", 6, 154.0m, null, null, true, "Signal Toothpaste 120g", 220m, 100m, "Pcs", 198.0m },
                    { 87, "1087", 6, 140.0m, null, null, true, "Clogard Toothpaste 120g", 200m, 100m, "Pcs", 180.0m },
                    { 88, "1088", 6, 105.0m, null, null, true, "Supirivicky 70g", 150m, 100m, "Pcs", 135.0m },
                    { 89, "1089", 6, 91.0m, null, null, true, "Lifebuoy Soap 100g", 130m, 100m, "Pcs", 117.0m },
                    { 90, "1090", 6, 77.0m, null, null, true, "Sunlight Soap 100g", 110m, 100m, "Pcs", 99.0m },
                    { 91, "1091", 6, 105.0m, null, null, true, "Lux Soap 100g", 150m, 100m, "Pcs", 135.0m },
                    { 92, "1092", 6, 112.0m, null, null, true, "Baby Cheramy Soap 100g", 160m, 100m, "Pcs", 144.0m },
                    { 93, "1093", 6, 84.0m, null, null, true, "Kohomba Soap 90g", 120m, 100m, "Pcs", 108.0m },
                    { 94, "1094", 6, 315.0m, null, null, true, "Sunsilk Shampoo 180ml", 450m, 100m, "Pcs", 405.0m },
                    { 95, "1095", 6, 385.0m, null, null, true, "Clear Anti-Dandruff 180ml", 550m, 100m, "Pcs", 495.0m },
                    { 96, "1096", 6, 175.0m, null, null, true, "Lifebuoy Shampoo 90ml", 250m, 100m, "Pcs", 225.0m },
                    { 97, "1097", 6, 140.0m, null, null, true, "Kumarika Hair Oil 100ml", 200m, 100m, "Pcs", 180.0m },
                    { 98, "1098", 6, 175.0m, null, null, true, "Fair & Lovely Cream 25g", 250m, 100m, "Pcs", 225.0m },
                    { 99, "1099", 6, 210.0m, null, null, true, "Ponds Face Wash 50g", 300m, 100m, "Pcs", 270.0m },
                    { 100, "1100", 6, 126.0m, null, null, true, "Gillette Razor (Blue II)", 180m, 100m, "Pcs", 162.0m },
                    { 101, "1101", 6, 175.0m, null, null, true, "Eva Sanitary Napkins (10s)", 250m, 100m, "Pcs", 225.0m },
                    { 102, "1102", 6, 154.0m, null, null, true, "Fems Sanitary Napkins (10s)", 220m, 100m, "Pcs", 198.0m },
                    { 103, "1103", 6, 245.0m, null, null, true, "Baby Cheramy Cologne 100ml", 350m, 100m, "Pcs", 315.0m },
                    { 104, "1104", 6, 196.0m, null, null, true, "Pears Baby Powder 100g", 280m, 100m, "Pcs", 252.0m },
                    { 105, "1105", 6, 70.0m, null, null, true, "Dettol Plaster (5s)", 100m, 100m, "Pcs", 90.0m },
                    { 106, "1106", 7, 455.0m, null, null, true, "Sunlight Washing Powder 1kg", 650m, 100m, "Pcs", 585.0m },
                    { 107, "1107", 7, 595.0m, null, null, true, "Surf Excel 1kg", 850m, 100m, "Pcs", 765.0m },
                    { 108, "1108", 7, 420.0m, null, null, true, "Diva Washing Powder 1kg", 600m, 100m, "Pcs", 540.0m },
                    { 109, "1109", 7, 245.0m, null, null, true, "Vim Dishwash Liquid 250ml", 350m, 100m, "Pcs", 315.0m },
                    { 110, "1110", 7, 140.0m, null, null, true, "Vim Dishwash Bar 300g", 200m, 100m, "Pcs", 180.0m },
                    { 111, "1111", 7, 385.0m, null, null, true, "Harpic Toilet Cleaner 500ml", 550m, 100m, "Pcs", 495.0m },
                    { 112, "1112", 7, 455.0m, null, null, true, "Lysol Floor Cleaner 500ml", 650m, 100m, "Pcs", 585.0m },
                    { 113, "1113", 7, 175.0m, null, null, true, "Mortein Mosquito Coil", 250m, 100m, "Pcs", 225.0m },
                    { 114, "1114", 7, 154.0m, null, null, true, "Ninja Mosquito Coil", 220m, 100m, "Pcs", 198.0m },
                    { 115, "1115", 7, 315.0m, null, null, true, "Dettol Antiseptic Liquid 100ml", 450m, 100m, "Pcs", 405.0m },
                    { 116, "1116", 7, 245.0m, null, null, true, "Flora Tissues (100 Pulls)", 350m, 100m, "Pcs", 315.0m },
                    { 117, "1117", 7, 84.0m, null, null, true, "Flora Toilet Roll", 120m, 100m, "Pcs", 108.0m },
                    { 118, "1118", 7, 245.0m, null, null, true, "Garbage Bags (Large, 10s)", 350m, 100m, "Pcs", 315.0m },
                    { 119, "1119", 7, 10.5m, null, null, true, "Matches (Gini Kuru) Pack", 15m, 100m, "Pcs", 13.5m },
                    { 120, "1120", 7, 105.0m, null, null, true, "Candles (5 Pack)", 150m, 100m, "Pcs", 135.0m },
                    { 121, "1121", 7, 70.0m, null, null, true, "Scouring Pad (Sponge)", 100m, 100m, "Pcs", 90.0m },
                    { 122, "1122", 7, 455.0m, null, null, true, "Broom (Idala)", 650m, 100m, "Pcs", 585.0m },
                    { 123, "1123", 7, 315.0m, null, null, true, "Mop Head", 450m, 100m, "Pcs", 405.0m },
                    { 124, "1124", 7, 280.0m, null, null, true, "Shopping Bags (100s)", 400m, 100m, "Pcs", 360.0m },
                    { 125, "1125", 7, 525.0m, null, null, true, "Aluminium Foil Roll", 750m, 100m, "Pcs", 675.0m },
                    { 126, "1126", 8, 315.0m, null, null, true, "Big Onion 1kg", 450m, 100m, "Pcs", 405.0m },
                    { 127, "1127", 8, 455.0m, null, null, true, "Red Onion 1kg", 650m, 100m, "Pcs", 585.0m },
                    { 128, "1128", 8, 245.0m, null, null, true, "Potatoes (Ala) 1kg", 350m, 100m, "Pcs", 315.0m },
                    { 129, "1129", 8, 525.0m, null, null, true, "Garlic (Sudulunu) 500g", 750m, 100m, "Pcs", 675.0m },
                    { 130, "1130", 8, 210.0m, null, null, true, "Lime (Dehi) 250g", 300m, 100m, "Pcs", 270.0m },
                    { 131, "1131", 8, 140.0m, null, null, true, "Green Chilli (Amu Miris) 250g", 200m, 100m, "Pcs", 180.0m },
                    { 132, "1132", 8, 175.0m, null, null, true, "Tomatoes 500g", 250m, 100m, "Pcs", 225.0m },
                    { 133, "1133", 8, 245.0m, null, null, true, "Carrot 500g", 350m, 100m, "Pcs", 315.0m },
                    { 134, "1134", 8, 315.0m, null, null, true, "Banana (Kolikuttu) 1kg", 450m, 100m, "Pcs", 405.0m },
                    { 135, "1135", 8, 140.0m, null, null, true, "Papaya 1kg", 200m, 100m, "Pcs", 180.0m },
                    { 136, "1136", 9, 595.0m, null, null, true, "Captain Salmon (Tin Fish) 425g", 850m, 100m, "Pcs", 765.0m },
                    { 137, "1137", 9, 525.0m, null, null, true, "Highland Canned Fish 425g", 750m, 100m, "Pcs", 675.0m },
                    { 138, "1138", 9, 455.0m, null, null, true, "Kist Jam (Mixed Fruit) 500g", 650m, 100m, "Pcs", 585.0m },
                    { 139, "1139", 9, 385.0m, null, null, true, "MD Strawberry Jam 300g", 550m, 100m, "Pcs", 495.0m },
                    { 140, "1140", 9, 84.0m, null, null, true, "Prima Kottu Mee (Chicken) 80g", 120m, 100m, "Pcs", 108.0m },
                    { 141, "1141", 9, 77.0m, null, null, true, "Maggi 2-Minute Noodles 75g", 110m, 100m, "Pcs", 99.0m },
                    { 142, "1142", 9, 420.0m, null, null, true, "Kist Baked Beans 400g", 600m, 100m, "Pcs", 540.0m },
                    { 143, "1143", 9, 385.0m, null, null, true, "Canned Button Mushrooms", 550m, 100m, "Pcs", 495.0m },
                    { 144, "1144", 9, 315.0m, null, null, true, "Sweet Corn Tin 400g", 450m, 100m, "Pcs", 405.0m },
                    { 145, "1145", 9, 595.0m, null, null, true, "Coconut Milk Powder (Maggi) 300g", 850m, 100m, "Pcs", 765.0m },
                    { 146, "1146", 10, 126.0m, null, null, true, "Sliced Bread (Roast)", 180m, 100m, "Pcs", 162.0m },
                    { 147, "1147", 10, 133.0m, null, null, true, "Sliced Bread (Soft)", 190m, 100m, "Pcs", 171.0m },
                    { 148, "1148", 10, 70.0m, null, null, true, "Fish Bun (Malu Paan)", 100m, 100m, "Pcs", 90.0m },
                    { 149, "1149", 10, 63.0m, null, null, true, "Tea Bun (Kimbula)", 90m, 100m, "Pcs", 81.0m },
                    { 150, "1150", 10, 595.0m, null, null, true, "Butter Cake 500g", 850m, 100m, "Pcs", 765.0m }
                });

            migrationBuilder.InsertData(
                table: "Promotions",
                columns: new[] { "Id", "BuyQuantity", "DiscountValue", "EndDate", "GetQuantity", "IsActive", "Name", "ProductId", "StartDate", "Type" },
                values: new object[,]
                {
                    { 1, 1m, 0m, null, 1m, true, "BOGO Biscuits", 31, null, "BOGO" },
                    { 2, 5m, 50m, null, 0m, true, "Bulk Sugar Discount", 27, null, "FixedPriceQuantity" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CashTransactions_ShiftId",
                table: "CashTransactions",
                column: "ShiftId");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_PhoneNumber",
                table: "Customers",
                column: "PhoneNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_OrderId",
                table: "OrderItems",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_ProductId",
                table: "OrderItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UserId",
                table: "Orders",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductBatches_ProductId",
                table: "ProductBatches",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_Barcode",
                table: "Products",
                column: "Barcode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductTaxes_ProductId",
                table: "ProductTaxes",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductTaxes_TaxId",
                table: "ProductTaxes",
                column: "TaxId");

            migrationBuilder.CreateIndex(
                name: "IX_Promotions_ProductId",
                table: "Promotions",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderItems_ProductId",
                table: "PurchaseOrderItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrderItems_PurchaseOrderId",
                table: "PurchaseOrderItems",
                column: "PurchaseOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseOrders_SupplierId",
                table: "PurchaseOrders",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_ReturnOrderItems_ProductId",
                table: "ReturnOrderItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ReturnOrderItems_ReturnOrderId",
                table: "ReturnOrderItems",
                column: "ReturnOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_ReturnOrders_OriginalOrderId",
                table: "ReturnOrders",
                column: "OriginalOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_Shifts_UserId",
                table: "Shifts",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CashTransactions");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "OrderItems");

            migrationBuilder.DropTable(
                name: "ProductBatches");

            migrationBuilder.DropTable(
                name: "ProductTaxes");

            migrationBuilder.DropTable(
                name: "Promotions");

            migrationBuilder.DropTable(
                name: "PurchaseOrderItems");

            migrationBuilder.DropTable(
                name: "ReturnOrderItems");

            migrationBuilder.DropTable(
                name: "Shifts");

            migrationBuilder.DropTable(
                name: "Taxes");

            migrationBuilder.DropTable(
                name: "PurchaseOrders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "ReturnOrders");

            migrationBuilder.DropTable(
                name: "Suppliers");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
