using System;

namespace PosApp.Models;

public class Shift
{
    public int Id { get; set; }
    
    public int UserId { get; set; }
    public User? User { get; set; }
    
    public DateTime StartTime { get; set; } = DateTime.Now;
    
    public DateTime? EndTime { get; set; }
    
    public decimal OpeningFloat { get; set; }
    
    public decimal ExpectedCashAmount { get; set; }
    
    public decimal ActualCashAmount { get; set; }
    
    public string Status { get; set; } = "Open"; // "Open", "Closed"
}
