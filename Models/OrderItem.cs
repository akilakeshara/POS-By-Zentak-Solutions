namespace PosApp.Models;

public class OrderItem
{
    public int Id { get; set; }
    
    public int OrderId { get; set; }
    public Order? Order { get; set; }
    
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    
    public decimal Quantity { get; set; }
    
    public decimal UnitPrice { get; set; }
    
    public decimal TaxAmount { get; set; }
    
    public decimal UnitCost { get; set; }
    
    public decimal DiscountAmount { get; set; }
    
    public decimal Subtotal => (Quantity * UnitPrice) + TaxAmount - DiscountAmount;
}
