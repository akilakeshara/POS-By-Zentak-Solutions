using System.Collections.Generic;

namespace PosApp.Models;

public class Tax
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal RatePercentage { get; set; }
    public bool IsActive { get; set; } = true;
    
    public ICollection<ProductTax> ProductTaxes { get; set; } = new List<ProductTax>();
}
