using Microsoft.EntityFrameworkCore;
using PosApp.Data;
using PosApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PosApp.Services;

public class PromotionService : IPromotionService
{
    private readonly ApplicationDbContext _context;

    public PromotionService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Promotion>> GetActivePromotionsAsync()
    {
        var now = DateTime.Now;
        return await _context.Promotions
            .Where(p => p.IsActive 
                        && (!p.StartDate.HasValue || p.StartDate <= now)
                        && (!p.EndDate.HasValue || p.EndDate >= now))
            .ToListAsync();
    }

    public async Task<decimal> CalculateDiscountAsync(OrderItem item)
    {
        if (item.Product == null) return 0m;

        var promotions = await GetActivePromotionsAsync();
        
        // Find promotions applicable to this specific product
        var productPromos = promotions.Where(p => p.ProductId == item.ProductId).ToList();

        decimal totalDiscount = 0m;

        foreach (var promo in productPromos)
        {
            if (promo.Type == "BOGO")
            {
                // e.g. Buy 2 Get 1 Free
                decimal requiredTotalUnits = promo.BuyQuantity + promo.GetQuantity;
                
                if (item.Quantity >= requiredTotalUnits)
                {
                    // How many times does this promotion apply?
                    decimal timesApplied = Math.Floor(item.Quantity / requiredTotalUnits);
                    
                    // The discount is the price of the 'GetQuantity' items
                    totalDiscount += timesApplied * promo.GetQuantity * item.UnitPrice;
                }
            }
            else if (promo.Type == "FixedPriceQuantity")
            {
                // e.g. Buy 5 for Rs. 50 (DiscountValue = 50 off the normal subtotal of those 5)
                if (item.Quantity >= promo.BuyQuantity)
                {
                    decimal timesApplied = Math.Floor(item.Quantity / promo.BuyQuantity);
                    totalDiscount += timesApplied * promo.DiscountValue;
                }
            }
            // Add percentage discount etc. here if needed
        }

        return totalDiscount;
    }
}
