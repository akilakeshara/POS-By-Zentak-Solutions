using System.ComponentModel.DataAnnotations;

namespace PosApp.Models;

public class Product
{
    public int Id { get; set; }
    
    [Required]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    public string Barcode { get; set; } = string.Empty;
    
    public string? Description { get; set; }
    
    public decimal Price { get; set; }
    
    public decimal WholesalePrice { get; set; }
    
    public decimal CostPrice { get; set; }
    
    public decimal StockQuantity { get; set; }
    
    public string UnitOfMeasure { get; set; } = "Pcs";
    
    public bool IsTaxInclusive { get; set; } = true;
    
    // As requested: Local file path only, no BLOBs
    public string? ImagePath { get; set; }
    
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
}
