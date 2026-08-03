using System;
using System.Collections.Generic;

namespace PosApp.Models;

public class PurchaseOrder
{
    public int Id { get; set; }
    
    public DateTime OrderDate { get; set; } = DateTime.Now;
    
    public int SupplierId { get; set; }
    public Supplier? Supplier { get; set; }
    
    public decimal TotalAmount { get; set; }
    
    public string Status { get; set; } = "Pending"; // Pending, Received, Cancelled
    
    public ICollection<PurchaseOrderItem> Items { get; set; } = new List<PurchaseOrderItem>();
}
