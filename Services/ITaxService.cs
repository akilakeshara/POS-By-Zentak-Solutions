using PosApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PosApp.Services;

public interface ITaxService
{
    Task<IEnumerable<Tax>> GetAllTaxesAsync();
    
    // Calculates the tax amount for a given product price and its associated taxes.
    // If product.IsTaxInclusive is true, it extracts the tax portion from the price.
    // If false, it calculates the additional tax amount.
    // For simplicity, we assume concurrent taxation (all percentages apply to base price).
    Task<decimal> CalculateTaxAmountAsync(Product product, decimal quantity, decimal currentUnitPrice);
}
