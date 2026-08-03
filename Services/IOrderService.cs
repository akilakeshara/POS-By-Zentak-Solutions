using PosApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PosApp.Services;

public interface IOrderService
{
    Task<Order> CreateOrderAsync(Order order);
    Task<IEnumerable<Order>> GetAllOrdersAsync();
    Task UpdateOrderAsync(Order order);
}
