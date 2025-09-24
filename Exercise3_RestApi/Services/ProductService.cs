using Exercise3_RestApi.Models;
using System.Collections.Concurrent;

namespace Exercise3_RestApi.Services;

public class ProductService : IProductService
{
    private readonly ConcurrentDictionary<int, Product> _products = new();
    private int _nextId = 1;

    public ProductService()
    {
        // Add some sample data
        _products.TryAdd(1, new Product { Id = 1, Name = "Laptop", Description = "High-performance laptop", Price = 999.99m, Stock = 10 });
        _products.TryAdd(2, new Product { Id = 2, Name = "Mouse", Description = "Wireless mouse", Price = 29.99m, Stock = 50 });
        _products.TryAdd(3, new Product { Id = 3, Name = "Keyboard", Description = "Mechanical keyboard", Price = 79.99m, Stock = 25 });
        _nextId = 4;
    }

    public Task<IEnumerable<Product>> GetAllProductsAsync()
    {
        return Task.FromResult(_products.Values.AsEnumerable());
    }

    public Task<Product?> GetProductByIdAsync(int id)
    {
        _products.TryGetValue(id, out var product);
        return Task.FromResult(product);
    }

    public Task<Product> CreateProductAsync(Product product)
    {
        product.Id = Interlocked.Increment(ref _nextId);
        product.CreatedAt = DateTime.UtcNow;
        _products.TryAdd(product.Id, product);
        return Task.FromResult(product);
    }

    public Task<Product?> UpdateProductAsync(int id, Product product)
    {
        if (_products.TryGetValue(id, out var existingProduct))
        {
            existingProduct.Name = product.Name;
            existingProduct.Description = product.Description;
            existingProduct.Price = product.Price;
            existingProduct.Stock = product.Stock;
            return Task.FromResult<Product?>(existingProduct);
        }
        return Task.FromResult<Product?>(null);
    }

    public Task<bool> DeleteProductAsync(int id)
    {
        return Task.FromResult(_products.TryRemove(id, out _));
    }
}
