using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PosApp.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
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
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    OrderDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "TEXT", nullable: false),
                    DiscountAmount = table.Column<decimal>(type: "TEXT", nullable: false),
                    PaymentMethod = table.Column<string>(type: "TEXT", nullable: false),
                    CustomerId = table.Column<int>(type: "INTEGER", nullable: true),
                    LoyaltyPointsEarned = table.Column<decimal>(type: "TEXT", nullable: false),
                    LoyaltyPointsUsed = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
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
                    CostPrice = table.Column<decimal>(type: "TEXT", nullable: false),
                    StockQuantity = table.Column<decimal>(type: "TEXT", nullable: false),
                    UnitOfMeasure = table.Column<string>(type: "TEXT", nullable: false),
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
                name: "OrderItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    OrderId = table.Column<int>(type: "INTEGER", nullable: false),
                    ProductId = table.Column<int>(type: "INTEGER", nullable: false),
                    Quantity = table.Column<decimal>(type: "TEXT", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "TEXT", nullable: false)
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
                table: "Users",
                columns: new[] { "Id", "PasswordHash", "Role", "Username" },
                values: new object[] { 1, "admin123", "Admin", "admin" });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Barcode", "CategoryId", "CostPrice", "Description", "ImagePath", "Name", "Price", "StockQuantity", "UnitOfMeasure" },
                values: new object[,]
                {
                    { 1, "1001", 1, 0m, null, null, "Keells Samba 5kg", 1150m, 100m, "Pcs" },
                    { 2, "1002", 1, 0m, null, null, "Araliya Nadu 5kg", 1050m, 100m, "Pcs" },
                    { 3, "1003", 1, 0m, null, null, "Nipuna Keeri Samba 5kg", 1450m, 100m, "Pcs" },
                    { 4, "1004", 1, 0m, null, null, "Crysbro Red Kekulu 5kg", 950m, 100m, "Pcs" },
                    { 5, "1005", 1, 0m, null, null, "White Kekulu 1kg (Loose)", 190m, 100m, "Pcs" },
                    { 6, "1006", 1, 0m, null, null, "Basmati Rice 1kg", 650m, 100m, "Pcs" },
                    { 7, "1007", 1, 0m, null, null, "Kurakkan Flour 400g", 280m, 100m, "Pcs" },
                    { 8, "1008", 1, 0m, null, null, "Prima Wheat Flour 1kg", 220m, 100m, "Pcs" },
                    { 9, "1009", 1, 0m, null, null, "Mung Beans 500g", 450m, 100m, "Pcs" },
                    { 10, "1010", 1, 0m, null, null, "Cowpea 500g", 380m, 100m, "Pcs" },
                    { 11, "1011", 1, 0m, null, null, "Dhal (Lentils) 1kg", 320m, 100m, "Pcs" },
                    { 12, "1012", 1, 0m, null, null, "Chickpeas (Kadala) 500g", 350m, 100m, "Pcs" },
                    { 13, "1013", 1, 0m, null, null, "Sago (Saw) 250g", 150m, 100m, "Pcs" },
                    { 14, "1014", 1, 0m, null, null, "Oats 400g", 550m, 100m, "Pcs" },
                    { 15, "1015", 1, 0m, null, null, "Corn Flour 100g", 80m, 100m, "Pcs" },
                    { 16, "1016", 2, 0m, null, null, "Wijaya Chilli Powder 100g", 180m, 100m, "Pcs" },
                    { 17, "1017", 2, 0m, null, null, "Wijaya Curry Powder 100g", 150m, 100m, "Pcs" },
                    { 18, "1018", 2, 0m, null, null, "Wijaya Roasted Curry Powder 100g", 160m, 100m, "Pcs" },
                    { 19, "1019", 2, 0m, null, null, "Turmeric Powder (Kaha) 50g", 80m, 100m, "Pcs" },
                    { 20, "1020", 2, 0m, null, null, "Pepper Powder (Gammiris) 50g", 120m, 100m, "Pcs" },
                    { 21, "1021", 2, 0m, null, null, "Mustard Seeds (Aba) 50g", 60m, 100m, "Pcs" },
                    { 22, "1022", 2, 0m, null, null, "Cumin Seeds (Suduru) 50g", 90m, 100m, "Pcs" },
                    { 23, "1023", 2, 0m, null, null, "Coriander Powder (Kottamalli) 100g", 140m, 100m, "Pcs" },
                    { 24, "1024", 2, 0m, null, null, "Cinnamon Sticks (Kurundu) 50g", 150m, 100m, "Pcs" },
                    { 25, "1025", 2, 0m, null, null, "Cardamom (Enasal) 20g", 250m, 100m, "Pcs" },
                    { 26, "1026", 2, 0m, null, null, "Cloves (Karabu Nati) 20g", 200m, 100m, "Pcs" },
                    { 27, "1027", 2, 0m, null, null, "Salt Packet 400g", 70m, 100m, "Pcs" },
                    { 28, "1028", 2, 0m, null, null, "Maliban Sugar 1kg", 310m, 100m, "Pcs" },
                    { 29, "1029", 2, 0m, null, null, "MD Tomato Sauce 400g", 420m, 100m, "Pcs" },
                    { 30, "1030", 2, 0m, null, null, "Maggi Chilli Sauce 400g", 450m, 100m, "Pcs" },
                    { 31, "1031", 2, 0m, null, null, "Knorr Chicken Cubes (2s)", 60m, 100m, "Pcs" },
                    { 32, "1032", 2, 0m, null, null, "Knorr Maldive Fish Cubes (2s)", 70m, 100m, "Pcs" },
                    { 33, "1033", 2, 0m, null, null, "Soya Sauce 200ml", 250m, 100m, "Pcs" },
                    { 34, "1034", 2, 0m, null, null, "Vinegar 350ml", 180m, 100m, "Pcs" },
                    { 35, "1035", 2, 0m, null, null, "Marmite 100g", 550m, 100m, "Pcs" },
                    { 36, "1036", 3, 0m, null, null, "Highland Milk Powder 400g", 1120m, 100m, "Pcs" },
                    { 37, "1037", 3, 0m, null, null, "Raththi Milk Powder 400g", 1150m, 100m, "Pcs" },
                    { 38, "1038", 3, 0m, null, null, "Anchor Milk Powder 400g", 1200m, 100m, "Pcs" },
                    { 39, "1039", 3, 0m, null, null, "Pelwatte Milk Powder 400g", 1100m, 100m, "Pcs" },
                    { 40, "1040", 3, 0m, null, null, "Highland Fresh Milk 1L", 450m, 100m, "Pcs" },
                    { 41, "1041", 3, 0m, null, null, "Kotmale Fresh Milk 1L", 480m, 100m, "Pcs" },
                    { 42, "1042", 3, 0m, null, null, "Highland Yoghurt 80g", 70m, 100m, "Pcs" },
                    { 43, "1043", 3, 0m, null, null, "Kotmale Yoghurt 80g", 75m, 100m, "Pcs" },
                    { 44, "1044", 3, 0m, null, null, "Newdale Yoghurt 80g", 70m, 100m, "Pcs" },
                    { 45, "1045", 3, 0m, null, null, "Astra Margarine 250g", 450m, 100m, "Pcs" },
                    { 46, "1046", 3, 0m, null, null, "Meadow Lea Margarine 250g", 430m, 100m, "Pcs" },
                    { 47, "1047", 3, 0m, null, null, "Happy Cow Cheese (8 Portions)", 850m, 100m, "Pcs" },
                    { 48, "1048", 3, 0m, null, null, "Kotmale Cheese Wedges", 750m, 100m, "Pcs" },
                    { 49, "1049", 3, 0m, null, null, "Brown Eggs (10 Pack)", 650m, 100m, "Pcs" },
                    { 50, "1050", 3, 0m, null, null, "White Eggs (10 Pack)", 600m, 100m, "Pcs" },
                    { 51, "1051", 4, 0m, null, null, "Maliban Lemon Puff 200g", 180m, 100m, "Pcs" },
                    { 52, "1052", 4, 0m, null, null, "Munchee Super Cream Cracker 190g", 160m, 100m, "Pcs" },
                    { 53, "1053", 4, 0m, null, null, "Maliban Marie 80g", 80m, 100m, "Pcs" },
                    { 54, "1054", 4, 0m, null, null, "Munchee Hawaiian Cookie 200g", 250m, 100m, "Pcs" },
                    { 55, "1055", 4, 0m, null, null, "Munchee Chocolate Biscuit 100g", 120m, 100m, "Pcs" },
                    { 56, "1056", 4, 0m, null, null, "Maliban Gold Marie 300g", 250m, 100m, "Pcs" },
                    { 57, "1057", 4, 0m, null, null, "Munchee Tikiri Marie 80g", 70m, 100m, "Pcs" },
                    { 58, "1058", 4, 0m, null, null, "Maliban Kome 40g", 50m, 100m, "Pcs" },
                    { 59, "1059", 4, 0m, null, null, "Ritzbury Chocolate 50g", 150m, 100m, "Pcs" },
                    { 60, "1060", 4, 0m, null, null, "Kandos Chocolate 50g", 140m, 100m, "Pcs" },
                    { 61, "1061", 4, 0m, null, null, "Ritzbury Pebbles 40g", 80m, 100m, "Pcs" },
                    { 62, "1062", 4, 0m, null, null, "Tipper (Onion) 50g", 60m, 100m, "Pcs" },
                    { 63, "1063", 4, 0m, null, null, "Tipper (Chilli) 50g", 60m, 100m, "Pcs" },
                    { 64, "1064", 4, 0m, null, null, "Cassava Chips 100g", 120m, 100m, "Pcs" },
                    { 65, "1065", 4, 0m, null, null, "Mixture (Murukku) 200g", 250m, 100m, "Pcs" },
                    { 66, "1066", 4, 0m, null, null, "Sunquick Jelly 40g", 70m, 100m, "Pcs" },
                    { 67, "1067", 4, 0m, null, null, "Kist Jelly 100g", 150m, 100m, "Pcs" },
                    { 68, "1068", 4, 0m, null, null, "Mentos Roll", 100m, 100m, "Pcs" },
                    { 69, "1069", 4, 0m, null, null, "Chupa Chups Lollypop", 30m, 100m, "Pcs" },
                    { 70, "1070", 4, 0m, null, null, "Tiktak 18g", 120m, 100m, "Pcs" },
                    { 71, "1071", 5, 0m, null, null, "Dilmah Tea Box 200g", 450m, 100m, "Pcs" },
                    { 72, "1072", 5, 0m, null, null, "Lipton Ceylonta 200g", 420m, 100m, "Pcs" },
                    { 73, "1073", 5, 0m, null, null, "Watawala Tea 200g", 430m, 100m, "Pcs" },
                    { 74, "1074", 5, 0m, null, null, "BOPF Loose Tea 100g", 180m, 100m, "Pcs" },
                    { 75, "1075", 5, 0m, null, null, "Nescafe Classic 50g", 750m, 100m, "Pcs" },
                    { 76, "1076", 5, 0m, null, null, "Milo Powder 400g", 950m, 100m, "Pcs" },
                    { 77, "1077", 5, 0m, null, null, "Nestomalt 400g", 850m, 100m, "Pcs" },
                    { 78, "1078", 5, 0m, null, null, "Viva 400g", 800m, 100m, "Pcs" },
                    { 79, "1079", 5, 0m, null, null, "Coca Cola 1.5L", 480m, 100m, "Pcs" },
                    { 80, "1080", 5, 0m, null, null, "Sprite 1.5L", 480m, 100m, "Pcs" },
                    { 81, "1081", 5, 0m, null, null, "EGB (Elephant House) 1.5L", 450m, 100m, "Pcs" },
                    { 82, "1082", 5, 0m, null, null, "Cream Soda (Elephant House) 1.5L", 450m, 100m, "Pcs" },
                    { 83, "1083", 5, 0m, null, null, "Sunquick Orange 330ml", 950m, 100m, "Pcs" },
                    { 84, "1084", 5, 0m, null, null, "Kist Nectar 1L", 550m, 100m, "Pcs" },
                    { 85, "1085", 5, 0m, null, null, "Highland Chocolate Milk 200ml", 120m, 100m, "Pcs" },
                    { 86, "1086", 6, 0m, null, null, "Signal Toothpaste 120g", 220m, 100m, "Pcs" },
                    { 87, "1087", 6, 0m, null, null, "Clogard Toothpaste 120g", 200m, 100m, "Pcs" },
                    { 88, "1088", 6, 0m, null, null, "Supirivicky 70g", 150m, 100m, "Pcs" },
                    { 89, "1089", 6, 0m, null, null, "Lifebuoy Soap 100g", 130m, 100m, "Pcs" },
                    { 90, "1090", 6, 0m, null, null, "Sunlight Soap 100g", 110m, 100m, "Pcs" },
                    { 91, "1091", 6, 0m, null, null, "Lux Soap 100g", 150m, 100m, "Pcs" },
                    { 92, "1092", 6, 0m, null, null, "Baby Cheramy Soap 100g", 160m, 100m, "Pcs" },
                    { 93, "1093", 6, 0m, null, null, "Kohomba Soap 90g", 120m, 100m, "Pcs" },
                    { 94, "1094", 6, 0m, null, null, "Sunsilk Shampoo 180ml", 450m, 100m, "Pcs" },
                    { 95, "1095", 6, 0m, null, null, "Clear Anti-Dandruff 180ml", 550m, 100m, "Pcs" },
                    { 96, "1096", 6, 0m, null, null, "Lifebuoy Shampoo 90ml", 250m, 100m, "Pcs" },
                    { 97, "1097", 6, 0m, null, null, "Kumarika Hair Oil 100ml", 200m, 100m, "Pcs" },
                    { 98, "1098", 6, 0m, null, null, "Fair & Lovely Cream 25g", 250m, 100m, "Pcs" },
                    { 99, "1099", 6, 0m, null, null, "Ponds Face Wash 50g", 300m, 100m, "Pcs" },
                    { 100, "1100", 6, 0m, null, null, "Gillette Razor (Blue II)", 180m, 100m, "Pcs" },
                    { 101, "1101", 6, 0m, null, null, "Eva Sanitary Napkins (10s)", 250m, 100m, "Pcs" },
                    { 102, "1102", 6, 0m, null, null, "Fems Sanitary Napkins (10s)", 220m, 100m, "Pcs" },
                    { 103, "1103", 6, 0m, null, null, "Baby Cheramy Cologne 100ml", 350m, 100m, "Pcs" },
                    { 104, "1104", 6, 0m, null, null, "Pears Baby Powder 100g", 280m, 100m, "Pcs" },
                    { 105, "1105", 6, 0m, null, null, "Dettol Plaster (5s)", 100m, 100m, "Pcs" },
                    { 106, "1106", 7, 0m, null, null, "Sunlight Washing Powder 1kg", 650m, 100m, "Pcs" },
                    { 107, "1107", 7, 0m, null, null, "Surf Excel 1kg", 850m, 100m, "Pcs" },
                    { 108, "1108", 7, 0m, null, null, "Diva Washing Powder 1kg", 600m, 100m, "Pcs" },
                    { 109, "1109", 7, 0m, null, null, "Vim Dishwash Liquid 250ml", 350m, 100m, "Pcs" },
                    { 110, "1110", 7, 0m, null, null, "Vim Dishwash Bar 300g", 200m, 100m, "Pcs" },
                    { 111, "1111", 7, 0m, null, null, "Harpic Toilet Cleaner 500ml", 550m, 100m, "Pcs" },
                    { 112, "1112", 7, 0m, null, null, "Lysol Floor Cleaner 500ml", 650m, 100m, "Pcs" },
                    { 113, "1113", 7, 0m, null, null, "Mortein Mosquito Coil", 250m, 100m, "Pcs" },
                    { 114, "1114", 7, 0m, null, null, "Ninja Mosquito Coil", 220m, 100m, "Pcs" },
                    { 115, "1115", 7, 0m, null, null, "Dettol Antiseptic Liquid 100ml", 450m, 100m, "Pcs" },
                    { 116, "1116", 7, 0m, null, null, "Flora Tissues (100 Pulls)", 350m, 100m, "Pcs" },
                    { 117, "1117", 7, 0m, null, null, "Flora Toilet Roll", 120m, 100m, "Pcs" },
                    { 118, "1118", 7, 0m, null, null, "Garbage Bags (Large, 10s)", 350m, 100m, "Pcs" },
                    { 119, "1119", 7, 0m, null, null, "Matches (Gini Kuru) Pack", 15m, 100m, "Pcs" },
                    { 120, "1120", 7, 0m, null, null, "Candles (5 Pack)", 150m, 100m, "Pcs" },
                    { 121, "1121", 7, 0m, null, null, "Scouring Pad (Sponge)", 100m, 100m, "Pcs" },
                    { 122, "1122", 7, 0m, null, null, "Broom (Idala)", 650m, 100m, "Pcs" },
                    { 123, "1123", 7, 0m, null, null, "Mop Head", 450m, 100m, "Pcs" },
                    { 124, "1124", 7, 0m, null, null, "Shopping Bags (100s)", 400m, 100m, "Pcs" },
                    { 125, "1125", 7, 0m, null, null, "Aluminium Foil Roll", 750m, 100m, "Pcs" },
                    { 126, "1126", 8, 0m, null, null, "Big Onion 1kg", 450m, 100m, "Pcs" },
                    { 127, "1127", 8, 0m, null, null, "Red Onion 1kg", 650m, 100m, "Pcs" },
                    { 128, "1128", 8, 0m, null, null, "Potatoes (Ala) 1kg", 350m, 100m, "Pcs" },
                    { 129, "1129", 8, 0m, null, null, "Garlic (Sudulunu) 500g", 750m, 100m, "Pcs" },
                    { 130, "1130", 8, 0m, null, null, "Lime (Dehi) 250g", 300m, 100m, "Pcs" },
                    { 131, "1131", 8, 0m, null, null, "Green Chilli (Amu Miris) 250g", 200m, 100m, "Pcs" },
                    { 132, "1132", 8, 0m, null, null, "Tomatoes 500g", 250m, 100m, "Pcs" },
                    { 133, "1133", 8, 0m, null, null, "Carrot 500g", 350m, 100m, "Pcs" },
                    { 134, "1134", 8, 0m, null, null, "Banana (Kolikuttu) 1kg", 450m, 100m, "Pcs" },
                    { 135, "1135", 8, 0m, null, null, "Papaya 1kg", 200m, 100m, "Pcs" },
                    { 136, "1136", 9, 0m, null, null, "Captain Salmon (Tin Fish) 425g", 850m, 100m, "Pcs" },
                    { 137, "1137", 9, 0m, null, null, "Highland Canned Fish 425g", 750m, 100m, "Pcs" },
                    { 138, "1138", 9, 0m, null, null, "Kist Jam (Mixed Fruit) 500g", 650m, 100m, "Pcs" },
                    { 139, "1139", 9, 0m, null, null, "MD Strawberry Jam 300g", 550m, 100m, "Pcs" },
                    { 140, "1140", 9, 0m, null, null, "Prima Kottu Mee (Chicken) 80g", 120m, 100m, "Pcs" },
                    { 141, "1141", 9, 0m, null, null, "Maggi 2-Minute Noodles 75g", 110m, 100m, "Pcs" },
                    { 142, "1142", 9, 0m, null, null, "Kist Baked Beans 400g", 600m, 100m, "Pcs" },
                    { 143, "1143", 9, 0m, null, null, "Canned Button Mushrooms", 550m, 100m, "Pcs" },
                    { 144, "1144", 9, 0m, null, null, "Sweet Corn Tin 400g", 450m, 100m, "Pcs" },
                    { 145, "1145", 9, 0m, null, null, "Coconut Milk Powder (Maggi) 300g", 850m, 100m, "Pcs" },
                    { 146, "1146", 10, 0m, null, null, "Sliced Bread (Roast)", 180m, 100m, "Pcs" },
                    { 147, "1147", 10, 0m, null, null, "Sliced Bread (Soft)", 190m, 100m, "Pcs" },
                    { 148, "1148", 10, 0m, null, null, "Fish Bun (Malu Paan)", 100m, 100m, "Pcs" },
                    { 149, "1149", 10, 0m, null, null, "Tea Bun (Kimbula)", 90m, 100m, "Pcs" },
                    { 150, "1150", 10, 0m, null, null, "Butter Cake 500g", 850m, 100m, "Pcs" }
                });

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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "OrderItems");

            migrationBuilder.DropTable(
                name: "ProductBatches");

            migrationBuilder.DropTable(
                name: "PurchaseOrderItems");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "PurchaseOrders");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Suppliers");
        }
    }
}
