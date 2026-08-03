using Microsoft.EntityFrameworkCore;
using PosApp.Data;
using PosApp.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PosApp.Services;

public class TaxService : ITaxService
{
    private readonly ApplicationDbContext _context;

    public TaxService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Tax>> GetAllTaxesAsync()
    {
        return await _context.Taxes.ToListAsync();
    }

    public async Task<decimal> CalculateTaxAmountAsync(Product product, decimal quantity, decimal currentUnitPrice)
    {
        if (product == null) return 0m;

        // Fetch taxes linked to this product (e.g. VAT, SSCL)
        // Note: For a real app, this should be eager-loaded or cached.
        var productTaxes = await _context.ProductTaxes
            .Include(pt => pt.Tax)
            .Where(pt => pt.ProductId == product.Id && pt.Tax != null && pt.Tax.IsActive)
            .ToListAsync();

        if (!productTaxes.Any())
        {
            // Fallback: apply all active taxes if no specific product mapping exists
            // This is just a simplification for demo purposes if we haven't mapped them yet.
            var allTaxes = await _context.Taxes.Where(t => t.IsActive).ToListAsync();
            
            decimal totalRate = allTaxes.Sum(t => t.RatePercentage) / 100m;
            decimal lineTotal = currentUnitPrice * quantity;

            if (product.IsTaxInclusive)
            {
                // Exclusive Price = Inclusive Price / (1 + Rate)
                // Tax Amount = Inclusive Price - Exclusive Price
                decimal exclusivePrice = lineTotal / (1m + totalRate);
                return lineTotal - exclusivePrice;
            }
            else
            {
                return lineTotal * totalRate;
            }
        }
        else
        {
            decimal totalRate = productTaxes.Sum(pt => pt.Tax!.RatePercentage) / 100m;
            decimal lineTotal = currentUnitPrice * quantity;
            
            if (product.IsTaxInclusive)
            {
                decimal exclusivePrice = lineTotal / (1m + totalRate);
                return lineTotal - exclusivePrice;
            }
            else
            {
                return lineTotal * totalRate;
            }
        }
    }
}
