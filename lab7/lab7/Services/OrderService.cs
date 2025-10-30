using lab7.Models;

namespace lab7.Services;

public class OrderService : IOrderService
{
    private readonly List<Order> _orders = new();
    private int _nextOrderId = 1;
    private readonly ILogger<OrderService> _logger;

    public OrderService(ILogger<OrderService> logger)
    {
        _logger = logger;
        _logger.LogInformation("OrderService initialized");
    }

    public Order CreateOrder(string customerName, List<OrderItem> items)
    {
        using var scope = _logger.BeginScope("OrderCreation for customer: {CustomerName}", customerName);

        _logger.LogInformation("Creating new order with {ItemCount} items", items.Count);

        if (string.IsNullOrWhiteSpace(customerName))
        {
            _logger.LogError("Order creation failed: Customer name is required");
            throw new ArgumentException("Customer name is required", nameof(customerName));
        }

        if (items == null || !items.Any())
        {
            _logger.LogError("Order creation failed: Order must contain at least one item");
            throw new ArgumentException("Order must contain at least one item", nameof(items));
        }

        var totalAmount = items.Sum(item => item.Quantity * item.Price);

        _logger.LogDebug("Calculated total amount: {TotalAmount}", totalAmount);

        var order = new Order
        {
            Id = _nextOrderId++,
            CustomerName = customerName,
            Items = items,
            TotalAmount = totalAmount,
            OrderDate = DateTime.UtcNow,
            Status = "Pending"
        };

        _orders.Add(order);

        _logger.LogInformation("Order created successfully: OrderID: {OrderId}, Total: {TotalAmount}, Items: {ItemCount}",
            order.Id, order.TotalAmount, order.Items.Count);

        return order;
    }

    public Order? GetOrderById(int id)
    {
        _logger.LogDebug("Retrieving order with ID: {OrderId}", id);

        var order = _orders.FirstOrDefault(o => o.Id == id);

        if (order == null)
        {
            _logger.LogWarning("Order with ID {OrderId} not found", id);
        }
        else
        {
            _logger.LogDebug("Found order: ID: {OrderId}, Customer: {CustomerName}, Status: {Status}",
                order.Id, order.CustomerName, order.Status);
        }

        return order;
    }

    public List<Order> GetAllOrders()
    {
        _logger.LogDebug("Retrieving all orders. Total: {OrderCount}", _orders.Count);
        return _orders;
    }

    public bool UpdateOrderStatus(int id, string status)
    {
        using var scope = _logger.BeginScope("OrderStatusUpdate for OrderID: {OrderId}", id);

        _logger.LogInformation("Updating order status to: {NewStatus}", status);

        var order = GetOrderById(id);
        if (order == null)
        {
            _logger.LogError("Status update failed: Order with ID {OrderId} not found", id);
            return false;
        }

        var oldStatus = order.Status;
        order.Status = status;

        _logger.LogInformation("Order status updated: {OrderId} - {OldStatus} -> {NewStatus}",
            order.Id, oldStatus, order.Status);

        return true;
    }
}