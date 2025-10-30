using lab7.Models;

namespace lab7.Services;

public interface IProductService
{
    List<Product> GetAllProducts();
    Product? GetProductById(int id);
    Product AddProduct(Product product);
    bool UpdateProduct(int id, Product product);
    bool DeleteProduct(int id);
}