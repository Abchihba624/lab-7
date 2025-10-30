using Microsoft.AspNetCore.Mvc;
using lab7.Models;
using lab7.Services;

namespace lab7.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(IOrderService orderService, ILogger<OrdersController> logger)
    {
        _orderService = orderService;
        _logger = logger;
        _logger.LogInformation("OrdersController initialized");
    }

    [HttpPost]
    public IActionResult CreateOrder([FromBody] CreateOrderRequest request)
    {
        _logger.LogDebug("POST request to create order for customer: {CustomerName}", request?.CustomerName);

        if (request == null)
        {
            _logger.LogWarning("Create order failed: Request body is null");
            return BadRequest("Order data is required");
        }

        try
        {
            var order = _orderService.CreateOrder(request.CustomerName, request.Items);

            _logger.LogInformation("Order created successfully: OrderID: {OrderId}, Customer: {CustomerName}",
                order.Id, order.CustomerName);

            return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, order);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning("Create order failed: {ErrorMessage}", ex.Message);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while creating order for customer: {CustomerName}", request.CustomerName);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("{id}")]
    public IActionResult GetOrder(int id)
    {
        _logger.LogDebug("GET request for order with ID: {OrderId}", id);

        var order = _orderService.GetOrderById(id);
        if (order == null)
        {
            _logger.LogWarning("Order with ID {OrderId} not found", id);
            return NotFound($"Order with ID {id} not found");
        }

        _logger.LogDebug("Returning order: ID {OrderId}, Customer: {CustomerName}", order.Id, order.CustomerName);
        return Ok(order);
    }

    [HttpGet]
    public IActionResult GetAllOrders()
    {
        _logger.LogDebug("GET request for all orders");

        var orders = _orderService.GetAllOrders();
        _logger.LogInformation("Returning {OrderCount} orders", orders.Count);
        return Ok(orders);
    }

    [HttpPut("{id}/status")]
    public IActionResult UpdateOrderStatus(int id, [FromBody] UpdateOrderStatusRequest request)
    {
        _logger.LogDebug("PUT request to update status for order ID: {OrderId} to {NewStatus}", id, request?.Status);

        if (request == null || string.IsNullOrWhiteSpace(request.Status))
        {
            _logger.LogWarning("Update order status failed: Status is required");
            return BadRequest("Status is required");
        }

        var success = _orderService.UpdateOrderStatus(id, request.Status);
        if (!success)
        {
            _logger.LogWarning("Update order status failed: Order with ID {OrderId} not found", id);
            return NotFound($"Order with ID {id} not found");
        }

        _logger.LogInformation("Order status updated successfully: OrderID: {OrderId}, Status: {NewStatus}", id, request.Status);
        return NoContent();
    }
}

public class CreateOrderRequest
{
    public string CustomerName { get; set; } = string.Empty;
    public List<OrderItem> Items { get; set; } = new();
}

public class UpdateOrderStatusRequest
{
    public string Status { get; set; } = string.Empty;
}