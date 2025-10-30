using Microsoft.AspNetCore.Mvc;
using lab7.Models;
using lab7.Services;

namespace lab7.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(IProductService productService, ILogger<ProductsController> logger)
    {
        _productService = productService;
        _logger = logger;
        _logger.LogInformation("ProductsController initialized");
    }

    [HttpGet]
    public IActionResult GetAllProducts()
    {
        _logger.LogDebug("GET request for all products");

        try
        {
            var products = _productService.GetAllProducts();
            _logger.LogInformation("Returning {ProductCount} products", products.Count);
            return Ok(products);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting all products");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("{id}")]
    public IActionResult GetProduct(int id)
    {
        _logger.LogDebug("GET request for product with ID: {ProductId}", id);

        var product = _productService.GetProductById(id);
        if (product == null)
        {
            _logger.LogWarning("Product with ID {ProductId} not found", id);
            return NotFound($"Product with ID {id} not found");
        }

        _logger.LogDebug("Returning product: {ProductName}", product.Name);
        return Ok(product);
    }

    [HttpPost]
    public IActionResult CreateProduct([FromBody] Product product)
    {
        _logger.LogDebug("POST request to create product: {ProductName}", product?.Name);

        if (product == null)
        {
            _logger.LogWarning("Create product failed: Request body is null");
            return BadRequest("Product data is required");
        }

        try
        {
            var createdProduct = _productService.AddProduct(product);
            _logger.LogInformation("Product created successfully: {ProductName} (ID: {ProductId})",
                createdProduct.Name, createdProduct.Id);

            return CreatedAtAction(nameof(GetProduct), new { id = createdProduct.Id }, createdProduct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while creating product: {ProductName}", product.Name);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPut("{id}")]
    public IActionResult UpdateProduct(int id, [FromBody] Product product)
    {
        _logger.LogDebug("PUT request to update product with ID: {ProductId}", id);

        if (product == null)
        {
            _logger.LogWarning("Update product failed: Request body is null");
            return BadRequest("Product data is required");
        }

        var success = _productService.UpdateProduct(id, product);
        if (!success)
        {
            _logger.LogWarning("Update product failed: Product with ID {ProductId} not found", id);
            return NotFound($"Product with ID {id} not found");
        }

        _logger.LogInformation("Product updated successfully: ID {ProductId}", id);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteProduct(int id)
    {
        _logger.LogDebug("DELETE request for product with ID: {ProductId}", id);

        var success = _productService.DeleteProduct(id);
        if (!success)
        {
            _logger.LogWarning("Delete product failed: Product with ID {ProductId} not found", id);
            return NotFound($"Product with ID {id} not found");
        }

        _logger.LogInformation("Product deleted successfully: ID {ProductId}", id);
        return NoContent();
    }
}