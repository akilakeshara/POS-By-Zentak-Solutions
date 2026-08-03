using System;

namespace PosApp.Models;

public class CashTransaction
{
    public int Id { get; set; }
    
    public int ShiftId { get; set; }
    public Shift? Shift { get; set; }
    
    public string Type { get; set; } = "Pay Out"; // "Pay In", "Pay Out"
    
    public decimal Amount { get; set; }
    
    public string Reason { get; set; } = string.Empty;
    
    public DateTime Timestamp { get; set; } = DateTime.Now;
}
