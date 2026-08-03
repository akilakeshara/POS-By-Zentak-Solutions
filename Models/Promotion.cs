using System;

namespace PosApp.Models;

public class Promotion
{
    public int Id { get; set; }
    
    public string Name { get; set; } = string.Empty;
    
    // e.g. "BOGO", "FixedPriceQuantity", "PercentageDiscount"
    public string Type { get; set; } = string.Empty;
    
    public int? ProductId { get; set; }
    public Product? Product { get; set; }
    
    public decimal BuyQuantity { get; set; }
    
    public decimal GetQuantity { get; set; }
    
    public decimal DiscountValue { get; set; }
    
    public DateTime? StartDate { get; set; }
    
    public DateTime? EndDate { get; set; }
    
    public bool IsActive { get; set; } = true;
}
