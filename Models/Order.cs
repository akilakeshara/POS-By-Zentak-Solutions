using System;
using System.Collections.Generic;

namespace PosApp.Models;

public class Order
{
    public int Id { get; set; }
    
    public DateTime OrderDate { get; set; } = DateTime.Now;
    
    public int? UserId { get; set; }
    public User? User { get; set; }
    
    public decimal TotalAmount { get; set; }
    
    public decimal TotalTaxAmount { get; set; }
    
    public decimal DiscountAmount { get; set; } = 0;
    
    public string PaymentMethod { get; set; } = "Cash"; // "Cash", "Card", "Split"
    
    public decimal CashAmount { get; set; }
    
    public decimal CardAmount { get; set; }
    
    public string Status { get; set; } = "Completed"; // "Completed", "Hold", "Voided"

    public int? CustomerId { get; set; }
    
    public decimal LoyaltyPointsEarned { get; set; }
    
    public decimal LoyaltyPointsUsed { get; set; }

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
