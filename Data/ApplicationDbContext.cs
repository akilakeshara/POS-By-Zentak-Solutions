using Microsoft.EntityFrameworkCore;
using PosApp.Models;
using System;
using System.IO;
using System.Collections.Generic;

namespace PosApp.Data;

public class ApplicationDbContext : DbContext
{
    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<ProductBatch> ProductBatches { get; set; }
    public DbSet<PurchaseOrder> PurchaseOrders { get; set; }
    public DbSet<PurchaseOrderItem> PurchaseOrderItems { get; set; }
    public DbSet<Tax> Taxes { get; set; }
    public DbSet<ProductTax> ProductTaxes { get; set; }
    public DbSet<Promotion> Promotions { get; set; }
    public DbSet<ReturnOrder> ReturnOrders { get; set; }
    public DbSet<ReturnOrderItem> ReturnOrderItems { get; set; }
    public DbSet<Shift> Shifts { get; set; }
    public DbSet<CashTransaction> CashTransactions { get; set; }
    public string DbPath { get; }

    public ApplicationDbContext()
    {
        var folder = Environment.SpecialFolder.LocalApplicationData;
        var path = Environment.GetFolderPath(folder);
        DbPath = Path.Join(path, "posapp.db");
    }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite($"Data Source={DbPath}");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<Product>()
            .HasIndex(p => p.Barcode)
            .IsUnique();
            
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Rice & Grains", Description = "සහල් සහ ධාන්‍ය" },
            new Category { Id = 2, Name = "Spices & Condiments", Description = "කුළුබඩු" },
            new Category { Id = 3, Name = "Dairy & Eggs", Description = "කිරි සහ බිත්තර" },
            new Category { Id = 4, Name = "Snacks & Biscuits", Description = "බිස්කට් සහ කෙටි කෑම" },
            new Category { Id = 5, Name = "Beverages", Description = "බීම වර්ග" },
            new Category { Id = 6, Name = "Personal Care", Description = "පුද්ගලික සත්කාර" },
            new Category { Id = 7, Name = "Household & Cleaning", Description = "ගෘහස්ථ ද්‍රව්‍ය" },
            new Category { Id = 8, Name = "Vegetables & Fruits", Description = "එළවළු සහ පලතුරු" },
            new Category { Id = 9, Name = "Canned & Packaged", Description = "ටින් කෑම" },
            new Category { Id = 10, Name = "Bakery", Description = "බේකරි නිෂ්පාදන" }
        );

        var products = new List<Product>();
        int id = 1;

        // Helper to add products quickly
        void AddP(string name, decimal price, int cat, decimal stock = 100m)
        {
            products.Add(new Product { Id = id, Name = name, Barcode = (1000 + id).ToString(), Price = price, WholesalePrice = price * 0.9m, CostPrice = price * 0.7m, StockQuantity = stock, CategoryId = cat });
            id++;
        }

        // 1. Rice & Grains (15 items)
        AddP("Keells Samba 5kg", 1150m, 1);
        AddP("Araliya Nadu 5kg", 1050m, 1);
        AddP("Nipuna Keeri Samba 5kg", 1450m, 1);
        AddP("Crysbro Red Kekulu 5kg", 950m, 1);
        AddP("White Kekulu 1kg (Loose)", 190m, 1);
        AddP("Basmati Rice 1kg", 650m, 1);
        AddP("Kurakkan Flour 400g", 280m, 1);
        AddP("Prima Wheat Flour 1kg", 220m, 1);
        AddP("Mung Beans 500g", 450m, 1);
        AddP("Cowpea 500g", 380m, 1);
        AddP("Dhal (Lentils) 1kg", 320m, 1);
        AddP("Chickpeas (Kadala) 500g", 350m, 1);
        AddP("Sago (Saw) 250g", 150m, 1);
        AddP("Oats 400g", 550m, 1);
        AddP("Corn Flour 100g", 80m, 1);

        // 2. Spices & Condiments (20 items)
        AddP("Wijaya Chilli Powder 100g", 180m, 2);
        AddP("Wijaya Curry Powder 100g", 150m, 2);
        AddP("Wijaya Roasted Curry Powder 100g", 160m, 2);
        AddP("Turmeric Powder (Kaha) 50g", 80m, 2);
        AddP("Pepper Powder (Gammiris) 50g", 120m, 2);
        AddP("Mustard Seeds (Aba) 50g", 60m, 2);
        AddP("Cumin Seeds (Suduru) 50g", 90m, 2);
        AddP("Coriander Powder (Kottamalli) 100g", 140m, 2);
        AddP("Cinnamon Sticks (Kurundu) 50g", 150m, 2);
        AddP("Cardamom (Enasal) 20g", 250m, 2);
        AddP("Cloves (Karabu Nati) 20g", 200m, 2);
        AddP("Salt Packet 400g", 70m, 2);
        AddP("Maliban Sugar 1kg", 310m, 2);
        AddP("MD Tomato Sauce 400g", 420m, 2);
        AddP("Maggi Chilli Sauce 400g", 450m, 2);
        AddP("Knorr Chicken Cubes (2s)", 60m, 2);
        AddP("Knorr Maldive Fish Cubes (2s)", 70m, 2);
        AddP("Soya Sauce 200ml", 250m, 2);
        AddP("Vinegar 350ml", 180m, 2);
        AddP("Marmite 100g", 550m, 2);

        // 3. Dairy & Eggs (15 items)
        AddP("Highland Milk Powder 400g", 1120m, 3);
        AddP("Raththi Milk Powder 400g", 1150m, 3);
        AddP("Anchor Milk Powder 400g", 1200m, 3);
        AddP("Pelwatte Milk Powder 400g", 1100m, 3);
        AddP("Highland Fresh Milk 1L", 450m, 3);
        AddP("Kotmale Fresh Milk 1L", 480m, 3);
        AddP("Highland Yoghurt 80g", 70m, 3);
        AddP("Kotmale Yoghurt 80g", 75m, 3);
        AddP("Newdale Yoghurt 80g", 70m, 3);
        AddP("Astra Margarine 250g", 450m, 3);
        AddP("Meadow Lea Margarine 250g", 430m, 3);
        AddP("Happy Cow Cheese (8 Portions)", 850m, 3);
        AddP("Kotmale Cheese Wedges", 750m, 3);
        AddP("Brown Eggs (10 Pack)", 650m, 3);
        AddP("White Eggs (10 Pack)", 600m, 3);

        // 4. Snacks & Biscuits (20 items)
        AddP("Maliban Lemon Puff 200g", 180m, 4);
        AddP("Munchee Super Cream Cracker 190g", 160m, 4);
        AddP("Maliban Marie 80g", 80m, 4);
        AddP("Munchee Hawaiian Cookie 200g", 250m, 4);
        AddP("Munchee Chocolate Biscuit 100g", 120m, 4);
        AddP("Maliban Gold Marie 300g", 250m, 4);
        AddP("Munchee Tikiri Marie 80g", 70m, 4);
        AddP("Maliban Kome 40g", 50m, 4);
        AddP("Ritzbury Chocolate 50g", 150m, 4);
        AddP("Kandos Chocolate 50g", 140m, 4);
        AddP("Ritzbury Pebbles 40g", 80m, 4);
        AddP("Tipper (Onion) 50g", 60m, 4);
        AddP("Tipper (Chilli) 50g", 60m, 4);
        AddP("Cassava Chips 100g", 120m, 4);
        AddP("Mixture (Murukku) 200g", 250m, 4);
        AddP("Sunquick Jelly 40g", 70m, 4);
        AddP("Kist Jelly 100g", 150m, 4);
        AddP("Mentos Roll", 100m, 4);
        AddP("Chupa Chups Lollypop", 30m, 4);
        AddP("Tiktak 18g", 120m, 4);

        // 5. Beverages (15 items)
        AddP("Dilmah Tea Box 200g", 450m, 5);
        AddP("Lipton Ceylonta 200g", 420m, 5);
        AddP("Watawala Tea 200g", 430m, 5);
        AddP("BOPF Loose Tea 100g", 180m, 5);
        AddP("Nescafe Classic 50g", 750m, 5);
        AddP("Milo Powder 400g", 950m, 5);
        AddP("Nestomalt 400g", 850m, 5);
        AddP("Viva 400g", 800m, 5);
        AddP("Coca Cola 1.5L", 480m, 5);
        AddP("Sprite 1.5L", 480m, 5);
        AddP("EGB (Elephant House) 1.5L", 450m, 5);
        AddP("Cream Soda (Elephant House) 1.5L", 450m, 5);
        AddP("Sunquick Orange 330ml", 950m, 5);
        AddP("Kist Nectar 1L", 550m, 5);
        AddP("Highland Chocolate Milk 200ml", 120m, 5);

        // 6. Personal Care (20 items)
        AddP("Signal Toothpaste 120g", 220m, 6);
        AddP("Clogard Toothpaste 120g", 200m, 6);
        AddP("Supirivicky 70g", 150m, 6);
        AddP("Lifebuoy Soap 100g", 130m, 6);
        AddP("Sunlight Soap 100g", 110m, 6);
        AddP("Lux Soap 100g", 150m, 6);
        AddP("Baby Cheramy Soap 100g", 160m, 6);
        AddP("Kohomba Soap 90g", 120m, 6);
        AddP("Sunsilk Shampoo 180ml", 450m, 6);
        AddP("Clear Anti-Dandruff 180ml", 550m, 6);
        AddP("Lifebuoy Shampoo 90ml", 250m, 6);
        AddP("Kumarika Hair Oil 100ml", 200m, 6);
        AddP("Fair & Lovely Cream 25g", 250m, 6);
        AddP("Ponds Face Wash 50g", 300m, 6);
        AddP("Gillette Razor (Blue II)", 180m, 6);
        AddP("Eva Sanitary Napkins (10s)", 250m, 6);
        AddP("Fems Sanitary Napkins (10s)", 220m, 6);
        AddP("Baby Cheramy Cologne 100ml", 350m, 6);
        AddP("Pears Baby Powder 100g", 280m, 6);
        AddP("Dettol Plaster (5s)", 100m, 6);

        // 7. Household & Cleaning (20 items)
        AddP("Sunlight Washing Powder 1kg", 650m, 7);
        AddP("Surf Excel 1kg", 850m, 7);
        AddP("Diva Washing Powder 1kg", 600m, 7);
        AddP("Vim Dishwash Liquid 250ml", 350m, 7);
        AddP("Vim Dishwash Bar 300g", 200m, 7);
        AddP("Harpic Toilet Cleaner 500ml", 550m, 7);
        AddP("Lysol Floor Cleaner 500ml", 650m, 7);
        AddP("Mortein Mosquito Coil", 250m, 7);
        AddP("Ninja Mosquito Coil", 220m, 7);
        AddP("Dettol Antiseptic Liquid 100ml", 450m, 7);
        AddP("Flora Tissues (100 Pulls)", 350m, 7);
        AddP("Flora Toilet Roll", 120m, 7);
        AddP("Garbage Bags (Large, 10s)", 350m, 7);
        AddP("Matches (Gini Kuru) Pack", 15m, 7);
        AddP("Candles (5 Pack)", 150m, 7);
        AddP("Scouring Pad (Sponge)", 100m, 7);
        AddP("Broom (Idala)", 650m, 7);
        AddP("Mop Head", 450m, 7);
        AddP("Shopping Bags (100s)", 400m, 7);
        AddP("Aluminium Foil Roll", 750m, 7);

        // 8. Vegetables & Fruits (10 items)
        AddP("Big Onion 1kg", 450m, 8);
        AddP("Red Onion 1kg", 650m, 8);
        AddP("Potatoes (Ala) 1kg", 350m, 8);
        AddP("Garlic (Sudulunu) 500g", 750m, 8);
        AddP("Lime (Dehi) 250g", 300m, 8);
        AddP("Green Chilli (Amu Miris) 250g", 200m, 8);
        AddP("Tomatoes 500g", 250m, 8);
        AddP("Carrot 500g", 350m, 8);
        AddP("Banana (Kolikuttu) 1kg", 450m, 8);
        AddP("Papaya 1kg", 200m, 8);

        // 9. Canned & Packaged Food (10 items)
        AddP("Captain Salmon (Tin Fish) 425g", 850m, 9);
        AddP("Highland Canned Fish 425g", 750m, 9);
        AddP("Kist Jam (Mixed Fruit) 500g", 650m, 9);
        AddP("MD Strawberry Jam 300g", 550m, 9);
        AddP("Prima Kottu Mee (Chicken) 80g", 120m, 9);
        AddP("Maggi 2-Minute Noodles 75g", 110m, 9);
        AddP("Kist Baked Beans 400g", 600m, 9);
        AddP("Canned Button Mushrooms", 550m, 9);
        AddP("Sweet Corn Tin 400g", 450m, 9);
        AddP("Coconut Milk Powder (Maggi) 300g", 850m, 9);

        // 10. Bakery (5 items)
        AddP("Sliced Bread (Roast)", 180m, 10);
        AddP("Sliced Bread (Soft)", 190m, 10);
        AddP("Fish Bun (Malu Paan)", 100m, 10);
        AddP("Tea Bun (Kimbula)", 90m, 10);
        AddP("Butter Cake 500g", 850m, 10);

        modelBuilder.Entity<Product>().HasData(products);

        // Add a default admin user
        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, Username = "admin", PasswordHash = "admin123", Role = "Admin" }
        );

        modelBuilder.Entity<Customer>()
            .HasIndex(c => c.PhoneNumber)
            .IsUnique();
            
        modelBuilder.Entity<Tax>().HasData(
            new Tax { Id = 1, Name = "VAT", RatePercentage = 18m, IsActive = true },
            new Tax { Id = 2, Name = "SSCL", RatePercentage = 2.5m, IsActive = true }
        );
        
        modelBuilder.Entity<Promotion>().HasData(
            new Promotion { Id = 1, Name = "BOGO Biscuits", Type = "BOGO", ProductId = 31, BuyQuantity = 1, GetQuantity = 1, IsActive = true }, // Product 31 is Maliban Lemon Puff
            new Promotion { Id = 2, Name = "Bulk Sugar Discount", Type = "FixedPriceQuantity", ProductId = 27, BuyQuantity = 5, DiscountValue = 50, IsActive = true } // Product 27 is Maliban Sugar 1kg
        );
    }
}
