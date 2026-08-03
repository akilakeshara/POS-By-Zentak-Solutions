using PosApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PosApp.Services;

public interface IPromotionService
{
    Task<IEnumerable<Promotion>> GetActivePromotionsAsync();
    
    // Calculates the discount amount for a specific order item based on active promotions.
    Task<decimal> CalculateDiscountAsync(OrderItem item);
}
