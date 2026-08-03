namespace PosApp.Models;

public class ReturnOrderItem
{
    public int Id { get; set; }
    
    public int ReturnOrderId { get; set; }
    public ReturnOrder? ReturnOrder { get; set; }
    
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    
    public decimal QuantityReturned { get; set; }
    
    public decimal RefundAmount { get; set; }
}
