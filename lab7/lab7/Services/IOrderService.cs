using lab7.Models;

namespace lab7.Services;

public interface IOrderService
{
    Order CreateOrder(string customerName, List<OrderItem> items);
    Order? GetOrderById(int id);
    List<Order> GetAllOrders();
    bool UpdateOrderStatus(int id, string status);
}