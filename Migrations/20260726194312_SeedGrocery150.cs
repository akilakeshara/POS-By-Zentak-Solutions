using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PosApp.Migrations
{
    /// <inheritdoc />
    public partial class SeedGrocery150 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "Name" },
                values: new object[] { "සහල් සහ ධාන්‍ය", "Rice & Grains" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "Name" },
                values: new object[] { "කුළුබඩු", "Spices & Condiments" });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 3, "කිරි සහ බිත්තර", "Dairy & Eggs" },
                    { 4, "බිස්කට් සහ කෙටි කෑම", "Snacks & Biscuits" },
                    { 5, "බීම වර්ග", "Beverages" },
                    { 6, "පුද්ගලික සත්කාර", "Personal Care" },
                    { 7, "ගෘහස්ථ ද්‍රව්‍ය", "Household & Cleaning" },
                    { 8, "එළවළු සහ පලතුරු", "Vegetables & Fruits" },
                    { 9, "ටින් කෑම", "Canned & Packaged" },
                    { 10, "බේකරි නිෂ්පාදන", "Bakery" }
                });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Name", "Price", "StockQuantity" },
                values: new object[] { "Keells Samba 5kg", 1150m, 100 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CategoryId", "Name", "Price", "StockQuantity" },
                values: new object[] { 1, "Araliya Nadu 5kg", 1050m, 100 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CategoryId", "Name", "Price", "StockQuantity" },
                values: new object[] { 1, "Nipuna Keeri Samba 5kg", 1450m, 100 });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Barcode", "CategoryId", "Description", "ImagePath", "Name", "Price", "StockQuantity" },
                values: new object[,]
                {
                    { 4, "1004", 1, null, null, "Crysbro Red Kekulu 5kg", 950m, 100 },
                    { 5, "1005", 1, null, null, "White Kekulu 1kg (Loose)", 190m, 100 },
                    { 6, "1006", 1, null, null, "Basmati Rice 1kg", 650m, 100 },
                    { 7, "1007", 1, null, null, "Kurakkan Flour 400g", 280m, 100 },
                    { 8, "1008", 1, null, null, "Prima Wheat Flour 1kg", 220m, 100 },
                    { 9, "1009", 1, null, null, "Mung Beans 500g", 450m, 100 },
                    { 10, "1010", 1, null, null, "Cowpea 500g", 380m, 100 },
                    { 11, "1011", 1, null, null, "Dhal (Lentils) 1kg", 320m, 100 },
                    { 12, "1012", 1, null, null, "Chickpeas (Kadala) 500g", 350m, 100 },
                    { 13, "1013", 1, null, null, "Sago (Saw) 250g", 150m, 100 },
                    { 14, "1014", 1, null, null, "Oats 400g", 550m, 100 },
                    { 15, "1015", 1, null, null, "Corn Flour 100g", 80m, 100 },
                    { 16, "1016", 2, null, null, "Wijaya Chilli Powder 100g", 180m, 100 },
                    { 17, "1017", 2, null, null, "Wijaya Curry Powder 100g", 150m, 100 },
                    { 18, "1018", 2, null, null, "Wijaya Roasted Curry Powder 100g", 160m, 100 },
                    { 19, "1019", 2, null, null, "Turmeric Powder (Kaha) 50g", 80m, 100 },
                    { 20, "1020", 2, null, null, "Pepper Powder (Gammiris) 50g", 120m, 100 },
                    { 21, "1021", 2, null, null, "Mustard Seeds (Aba) 50g", 60m, 100 },
                    { 22, "1022", 2, null, null, "Cumin Seeds (Suduru) 50g", 90m, 100 },
                    { 23, "1023", 2, null, null, "Coriander Powder (Kottamalli) 100g", 140m, 100 },
                    { 24, "1024", 2, null, null, "Cinnamon Sticks (Kurundu) 50g", 150m, 100 },
                    { 25, "1025", 2, null, null, "Cardamom (Enasal) 20g", 250m, 100 },
                    { 26, "1026", 2, null, null, "Cloves (Karabu Nati) 20g", 200m, 100 },
                    { 27, "1027", 2, null, null, "Salt Packet 400g", 70m, 100 },
                    { 28, "1028", 2, null, null, "Maliban Sugar 1kg", 310m, 100 },
                    { 29, "1029", 2, null, null, "MD Tomato Sauce 400g", 420m, 100 },
                    { 30, "1030", 2, null, null, "Maggi Chilli Sauce 400g", 450m, 100 },
                    { 31, "1031", 2, null, null, "Knorr Chicken Cubes (2s)", 60m, 100 },
                    { 32, "1032", 2, null, null, "Knorr Maldive Fish Cubes (2s)", 70m, 100 },
                    { 33, "1033", 2, null, null, "Soya Sauce 200ml", 250m, 100 },
                    { 34, "1034", 2, null, null, "Vinegar 350ml", 180m, 100 },
                    { 35, "1035", 2, null, null, "Marmite 100g", 550m, 100 },
                    { 36, "1036", 3, null, null, "Highland Milk Powder 400g", 1120m, 100 },
                    { 37, "1037", 3, null, null, "Raththi Milk Powder 400g", 1150m, 100 },
                    { 38, "1038", 3, null, null, "Anchor Milk Powder 400g", 1200m, 100 },
                    { 39, "1039", 3, null, null, "Pelwatte Milk Powder 400g", 1100m, 100 },
                    { 40, "1040", 3, null, null, "Highland Fresh Milk 1L", 450m, 100 },
                    { 41, "1041", 3, null, null, "Kotmale Fresh Milk 1L", 480m, 100 },
                    { 42, "1042", 3, null, null, "Highland Yoghurt 80g", 70m, 100 },
                    { 43, "1043", 3, null, null, "Kotmale Yoghurt 80g", 75m, 100 },
                    { 44, "1044", 3, null, null, "Newdale Yoghurt 80g", 70m, 100 },
                    { 45, "1045", 3, null, null, "Astra Margarine 250g", 450m, 100 },
                    { 46, "1046", 3, null, null, "Meadow Lea Margarine 250g", 430m, 100 },
                    { 47, "1047", 3, null, null, "Happy Cow Cheese (8 Portions)", 850m, 100 },
                    { 48, "1048", 3, null, null, "Kotmale Cheese Wedges", 750m, 100 },
                    { 49, "1049", 3, null, null, "Brown Eggs (10 Pack)", 650m, 100 },
                    { 50, "1050", 3, null, null, "White Eggs (10 Pack)", 600m, 100 },
                    { 51, "1051", 4, null, null, "Maliban Lemon Puff 200g", 180m, 100 },
                    { 52, "1052", 4, null, null, "Munchee Super Cream Cracker 190g", 160m, 100 },
                    { 53, "1053", 4, null, null, "Maliban Marie 80g", 80m, 100 },
                    { 54, "1054", 4, null, null, "Munchee Hawaiian Cookie 200g", 250m, 100 },
                    { 55, "1055", 4, null, null, "Munchee Chocolate Biscuit 100g", 120m, 100 },
                    { 56, "1056", 4, null, null, "Maliban Gold Marie 300g", 250m, 100 },
                    { 57, "1057", 4, null, null, "Munchee Tikiri Marie 80g", 70m, 100 },
                    { 58, "1058", 4, null, null, "Maliban Kome 40g", 50m, 100 },
                    { 59, "1059", 4, null, null, "Ritzbury Chocolate 50g", 150m, 100 },
                    { 60, "1060", 4, null, null, "Kandos Chocolate 50g", 140m, 100 },
                    { 61, "1061", 4, null, null, "Ritzbury Pebbles 40g", 80m, 100 },
                    { 62, "1062", 4, null, null, "Tipper (Onion) 50g", 60m, 100 },
                    { 63, "1063", 4, null, null, "Tipper (Chilli) 50g", 60m, 100 },
                    { 64, "1064", 4, null, null, "Cassava Chips 100g", 120m, 100 },
                    { 65, "1065", 4, null, null, "Mixture (Murukku) 200g", 250m, 100 },
                    { 66, "1066", 4, null, null, "Sunquick Jelly 40g", 70m, 100 },
                    { 67, "1067", 4, null, null, "Kist Jelly 100g", 150m, 100 },
                    { 68, "1068", 4, null, null, "Mentos Roll", 100m, 100 },
                    { 69, "1069", 4, null, null, "Chupa Chups Lollypop", 30m, 100 },
                    { 70, "1070", 4, null, null, "Tiktak 18g", 120m, 100 },
                    { 71, "1071", 5, null, null, "Dilmah Tea Box 200g", 450m, 100 },
                    { 72, "1072", 5, null, null, "Lipton Ceylonta 200g", 420m, 100 },
                    { 73, "1073", 5, null, null, "Watawala Tea 200g", 430m, 100 },
                    { 74, "1074", 5, null, null, "BOPF Loose Tea 100g", 180m, 100 },
                    { 75, "1075", 5, null, null, "Nescafe Classic 50g", 750m, 100 },
                    { 76, "1076", 5, null, null, "Milo Powder 400g", 950m, 100 },
                    { 77, "1077", 5, null, null, "Nestomalt 400g", 850m, 100 },
                    { 78, "1078", 5, null, null, "Viva 400g", 800m, 100 },
                    { 79, "1079", 5, null, null, "Coca Cola 1.5L", 480m, 100 },
                    { 80, "1080", 5, null, null, "Sprite 1.5L", 480m, 100 },
                    { 81, "1081", 5, null, null, "EGB (Elephant House) 1.5L", 450m, 100 },
                    { 82, "1082", 5, null, null, "Cream Soda (Elephant House) 1.5L", 450m, 100 },
                    { 83, "1083", 5, null, null, "Sunquick Orange 330ml", 950m, 100 },
                    { 84, "1084", 5, null, null, "Kist Nectar 1L", 550m, 100 },
                    { 85, "1085", 5, null, null, "Highland Chocolate Milk 200ml", 120m, 100 },
                    { 86, "1086", 6, null, null, "Signal Toothpaste 120g", 220m, 100 },
                    { 87, "1087", 6, null, null, "Clogard Toothpaste 120g", 200m, 100 },
                    { 88, "1088", 6, null, null, "Supirivicky 70g", 150m, 100 },
                    { 89, "1089", 6, null, null, "Lifebuoy Soap 100g", 130m, 100 },
                    { 90, "1090", 6, null, null, "Sunlight Soap 100g", 110m, 100 },
                    { 91, "1091", 6, null, null, "Lux Soap 100g", 150m, 100 },
                    { 92, "1092", 6, null, null, "Baby Cheramy Soap 100g", 160m, 100 },
                    { 93, "1093", 6, null, null, "Kohomba Soap 90g", 120m, 100 },
                    { 94, "1094", 6, null, null, "Sunsilk Shampoo 180ml", 450m, 100 },
                    { 95, "1095", 6, null, null, "Clear Anti-Dandruff 180ml", 550m, 100 },
                    { 96, "1096", 6, null, null, "Lifebuoy Shampoo 90ml", 250m, 100 },
                    { 97, "1097", 6, null, null, "Kumarika Hair Oil 100ml", 200m, 100 },
                    { 98, "1098", 6, null, null, "Fair & Lovely Cream 25g", 250m, 100 },
                    { 99, "1099", 6, null, null, "Ponds Face Wash 50g", 300m, 100 },
                    { 100, "1100", 6, null, null, "Gillette Razor (Blue II)", 180m, 100 },
                    { 101, "1101", 6, null, null, "Eva Sanitary Napkins (10s)", 250m, 100 },
                    { 102, "1102", 6, null, null, "Fems Sanitary Napkins (10s)", 220m, 100 },
                    { 103, "1103", 6, null, null, "Baby Cheramy Cologne 100ml", 350m, 100 },
                    { 104, "1104", 6, null, null, "Pears Baby Powder 100g", 280m, 100 },
                    { 105, "1105", 6, null, null, "Dettol Plaster (5s)", 100m, 100 },
                    { 106, "1106", 7, null, null, "Sunlight Washing Powder 1kg", 650m, 100 },
                    { 107, "1107", 7, null, null, "Surf Excel 1kg", 850m, 100 },
                    { 108, "1108", 7, null, null, "Diva Washing Powder 1kg", 600m, 100 },
                    { 109, "1109", 7, null, null, "Vim Dishwash Liquid 250ml", 350m, 100 },
                    { 110, "1110", 7, null, null, "Vim Dishwash Bar 300g", 200m, 100 },
                    { 111, "1111", 7, null, null, "Harpic Toilet Cleaner 500ml", 550m, 100 },
                    { 112, "1112", 7, null, null, "Lysol Floor Cleaner 500ml", 650m, 100 },
                    { 113, "1113", 7, null, null, "Mortein Mosquito Coil", 250m, 100 },
                    { 114, "1114", 7, null, null, "Ninja Mosquito Coil", 220m, 100 },
                    { 115, "1115", 7, null, null, "Dettol Antiseptic Liquid 100ml", 450m, 100 },
                    { 116, "1116", 7, null, null, "Flora Tissues (100 Pulls)", 350m, 100 },
                    { 117, "1117", 7, null, null, "Flora Toilet Roll", 120m, 100 },
                    { 118, "1118", 7, null, null, "Garbage Bags (Large, 10s)", 350m, 100 },
                    { 119, "1119", 7, null, null, "Matches (Gini Kuru) Pack", 15m, 100 },
                    { 120, "1120", 7, null, null, "Candles (5 Pack)", 150m, 100 },
                    { 121, "1121", 7, null, null, "Scouring Pad (Sponge)", 100m, 100 },
                    { 122, "1122", 7, null, null, "Broom (Idala)", 650m, 100 },
                    { 123, "1123", 7, null, null, "Mop Head", 450m, 100 },
                    { 124, "1124", 7, null, null, "Shopping Bags (100s)", 400m, 100 },
                    { 125, "1125", 7, null, null, "Aluminium Foil Roll", 750m, 100 },
                    { 126, "1126", 8, null, null, "Big Onion 1kg", 450m, 100 },
                    { 127, "1127", 8, null, null, "Red Onion 1kg", 650m, 100 },
                    { 128, "1128", 8, null, null, "Potatoes (Ala) 1kg", 350m, 100 },
                    { 129, "1129", 8, null, null, "Garlic (Sudulunu) 500g", 750m, 100 },
                    { 130, "1130", 8, null, null, "Lime (Dehi) 250g", 300m, 100 },
                    { 131, "1131", 8, null, null, "Green Chilli (Amu Miris) 250g", 200m, 100 },
                    { 132, "1132", 8, null, null, "Tomatoes 500g", 250m, 100 },
                    { 133, "1133", 8, null, null, "Carrot 500g", 350m, 100 },
                    { 134, "1134", 8, null, null, "Banana (Kolikuttu) 1kg", 450m, 100 },
                    { 135, "1135", 8, null, null, "Papaya 1kg", 200m, 100 },
                    { 136, "1136", 9, null, null, "Captain Salmon (Tin Fish) 425g", 850m, 100 },
                    { 137, "1137", 9, null, null, "Highland Canned Fish 425g", 750m, 100 },
                    { 138, "1138", 9, null, null, "Kist Jam (Mixed Fruit) 500g", 650m, 100 },
                    { 139, "1139", 9, null, null, "MD Strawberry Jam 300g", 550m, 100 },
                    { 140, "1140", 9, null, null, "Prima Kottu Mee (Chicken) 80g", 120m, 100 },
                    { 141, "1141", 9, null, null, "Maggi 2-Minute Noodles 75g", 110m, 100 },
                    { 142, "1142", 9, null, null, "Kist Baked Beans 400g", 600m, 100 },
                    { 143, "1143", 9, null, null, "Canned Button Mushrooms", 550m, 100 },
                    { 144, "1144", 9, null, null, "Sweet Corn Tin 400g", 450m, 100 },
                    { 145, "1145", 9, null, null, "Coconut Milk Powder (Maggi) 300g", 850m, 100 },
                    { 146, "1146", 10, null, null, "Sliced Bread (Roast)", 180m, 100 },
                    { 147, "1147", 10, null, null, "Sliced Bread (Soft)", 190m, 100 },
                    { 148, "1148", 10, null, null, "Fish Bun (Malu Paan)", 100m, 100 },
                    { 149, "1149", 10, null, null, "Tea Bun (Kimbula)", 90m, 100 },
                    { 150, "1150", 10, null, null, "Butter Cake 500g", 850m, 100 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 98);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 120);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 125);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 126);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 127);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 128);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 129);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 130);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 131);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 132);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 133);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 134);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 135);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 136);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 137);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 138);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 139);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 140);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 141);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 142);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 143);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 144);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 145);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 146);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 147);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 148);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 149);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 150);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "Name" },
                values: new object[] { "Drinks and coffees", "Beverages" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "Name" },
                values: new object[] { "Sandwiches and cakes", "Food" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Name", "Price", "StockQuantity" },
                values: new object[] { "Latte", 4.99m, 50 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CategoryId", "Name", "Price", "StockQuantity" },
                values: new object[] { 2, "Sandwich", 8.99m, 20 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CategoryId", "Name", "Price", "StockQuantity" },
                values: new object[] { 2, "Chocolate Cake", 5.99m, 15 });
        }
    }
}
