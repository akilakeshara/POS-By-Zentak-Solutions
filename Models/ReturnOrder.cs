using System;
using System.Collections.Generic;

namespace PosApp.Models;

public class ReturnOrder
{
    public int Id { get; set; }
    
    public DateTime ReturnDate { get; set; } = DateTime.Now;
    
    public int OriginalOrderId { get; set; }
    public Order? OriginalOrder { get; set; }
    
    public decimal TotalRefundAmount { get; set; }
    
    public string Reason { get; set; } = string.Empty;
    
    public int? ProcessedByUserId { get; set; }
    
    public ICollection<ReturnOrderItem> ReturnItems { get; set; } = new List<ReturnOrderItem>();
}
