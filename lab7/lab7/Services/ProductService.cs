using lab7.Models;

namespace lab7.Services;

public class ProductService : IProductService
{
    private readonly List<Product> _products = new()
    {
        new Product { Id = 1, Name = "Ноутбук", Description = "Игровой ноутбук", Price = 50000, Stock = 10, Category = "Электроника" },
        new Product { Id = 2, Name = "Мышь", Description = "Беспроводная мышь", Price = 1500, Stock = 25, Category = "Аксессуары" },
        new Product { Id = 3, Name = "Клавиатура", Description = "Механическая клавиатура", Price = 3000, Stock = 15, Category = "Аксессуары" }
    };

    private readonly ILogger<ProductService> _logger;

    public ProductService(ILogger<ProductService> logger)
    {
        _logger = logger;
        _logger.LogInformation("ProductService initialized with {ProductCount} products", _products.Count);
    }

    public List<Product> GetAllProducts()
    {
        _logger.LogDebug("Getting all products. Total: {ProductCount}", _products.Count);
        return _products;
    }

    public Product? GetProductById(int id)
    {
        _logger.LogDebug("Looking for product with ID: {ProductId}", id);

        var product = _products.FirstOrDefault(p => p.Id == id);

        if (product == null)
        {
            _logger.LogWarning("Product with ID {ProductId} not found", id);
        }
        else
        {
            _logger.LogDebug("Found product: {ProductName} (ID: {ProductId})", product.Name, product.Id);
        }

        return product;
    }

    public Product AddProduct(Product product)
    {
        if (product == null)
        {
            _logger.LogError("Attempt to add null product");
            throw new ArgumentNullException(nameof(product));
        }

        product.Id = _products.Count + 1;
        _products.Add(product);

        _logger.LogInformation("Product added successfully: {ProductName} (ID: {ProductId}, Price: {Price})",
            product.Name, product.Id, product.Price);

        return product;
    }

    public bool UpdateProduct(int id, Product product)
    {
        _logger.LogDebug("Attempting to update product with ID: {ProductId}", id);

        var existingProduct = GetProductById(id);
        if (existingProduct == null)
        {
            _logger.LogWarning("Update failed: Product with ID {ProductId} not found", id);
            return false;
        }

        existingProduct.Name = product.Name;
        existingProduct.Description = product.Description;
        existingProduct.Price = product.Price;
        existingProduct.Stock = product.Stock;
        existingProduct.Category = product.Category;

        _logger.LogInformation("Product updated successfully: {ProductName} (ID: {ProductId})",
            existingProduct.Name, existingProduct.Id);

        return true;
    }

    public bool DeleteProduct(int id)
    {
        _logger.LogDebug("Attempting to delete product with ID: {ProductId}", id);

        var product = GetProductById(id);
        if (product == null)
        {
            _logger.LogWarning("Delete failed: Product with ID {ProductId} not found", id);
            return false;
        }

        _products.Remove(product);
        _logger.LogInformation("Product deleted successfully: {ProductName} (ID: {ProductId})",
            product.Name, product.Id);

        return true;
    }
}