namespace PosApp.Models;

public class ProductTax
{
    public int Id { get; set; }
    
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    
    public int TaxId { get; set; }
    public Tax? Tax { get; set; }
}
