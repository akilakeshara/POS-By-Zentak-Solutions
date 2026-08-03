namespace PosApp.Models;

public class PurchaseOrderItem
{
    public int Id { get; set; }
    
    public int PurchaseOrderId { get; set; }
    public PurchaseOrder? PurchaseOrder { get; set; }
    
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    
    public decimal Quantity { get; set; }
    
    public decimal CostPrice { get; set; }
    
    public decimal Subtotal => Quantity * CostPrice;
}
