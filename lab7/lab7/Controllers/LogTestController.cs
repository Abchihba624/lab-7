using Microsoft.AspNetCore.Mvc;

namespace lab7.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LogTestController : ControllerBase
{
    private readonly ILogger<LogTestController> _logger;

    public LogTestController(ILogger<LogTestController> logger)
    {
        _logger = logger;
    }

    [HttpGet("levels")]
    public IActionResult TestLogLevels()
    {
        _logger.LogTrace("This is a TRACE message - most detailed");
        _logger.LogDebug("This is a DEBUG message - for debugging");
        _logger.LogInformation("This is an INFORMATION message - general info");
        _logger.LogWarning("This is a WARNING message - something unexpected");
        _logger.LogError("This is an ERROR message - something failed");
        _logger.LogCritical("This is a CRITICAL message - application failure");

        return Ok(new { message = "All log levels tested" });
    }

    [HttpGet("exception")]
    public IActionResult TestExceptionLogging()
    {
        try
        {
            _logger.LogInformation("Attempting operation that will fail");
            throw new InvalidOperationException("This is a test exception for logging");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while testing exception logging");
            return StatusCode(500, new { error = "Test exception was logged" });
        }
    }

    [HttpGet("structured")]
    public IActionResult TestStructuredLogging()
    {
        var product = new { Id = 123, Name = "Test Product", Price = 99.99m };
        var user = new { Username = "testuser", Role = "Admin" };
        var requestId = Guid.NewGuid();

        using var scope = _logger.BeginScope("RequestId: {RequestId}, User: {Username}", requestId, user.Username);

        _logger.LogInformation("Processing product {ProductId} for user {Username}", product.Id, user.Username);
        _logger.LogDebug("Product details: {ProductDetails}", product);

        // Simulate some processing
        _logger.LogInformation("Product {ProductName} processed successfully", product.Name);

        return Ok(new
        {
            message = "Structured logging test completed",
            requestId = requestId,
            product = product
        });
    }
}