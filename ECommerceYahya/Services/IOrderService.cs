using ECommerceYahya.Models;

namespace ECommerceYahya.Services
{
    public interface IOrderService
    {
        Task<Order> CreateOrderFromCartAsync(string userId);
        Task<List<Order>> GetOrdersForUserAsync(string userId);
        Task<List<Order>> GetAllOrdersAsync();
        Task UpdateOrderStatusAsync(int orderId, OrderStatus status);
    }
}
