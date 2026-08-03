using System.ComponentModel.DataAnnotations;

namespace PosApp.Models;

public class Supplier
{
    public int Id { get; set; }
    
    [Required]
    public string Name { get; set; } = string.Empty;
    
    public string? ContactNumber { get; set; }
    
    public string? Email { get; set; }
    
    public string? Address { get; set; }
}
