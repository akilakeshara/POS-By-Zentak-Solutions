using System;

namespace PosApp.Models;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public decimal LoyaltyPoints { get; set; }
    public string CustomerType { get; set; } = "Retail"; // Retail, Wholesale
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
