using System;

namespace PosApp.Models;

public class ProductBatch
{
    public int Id { get; set; }
    
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    
    public string BatchNumber { get; set; } = string.Empty;
    
    public DateTime? ExpiryDate { get; set; }
    
    public decimal Quantity { get; set; }
}
