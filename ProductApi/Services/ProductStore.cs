using ProductApi.Models;

namespace ProductApi.Services;

// Keeps products in memory. Data is lost when the app stops.
public class ProductStore
{
    private readonly Dictionary<int, Product> _products = new();
    private readonly Lock _lock = new();
    private int _nextId = 1;

    public List<Product> GetAll()
    {
        lock (_lock) return _products.Values.OrderBy(p => p.Id).ToList();
    }

    public Product? GetById(int id)
    {
        lock (_lock) return _products.GetValueOrDefault(id);
    }

    public Product Create(ProductRequest request)
    {
        lock (_lock)
        {
            var product = ToProduct(_nextId++, request);
            _products[product.Id] = product;
            return product;
        }
    }

    public bool Update(int id, ProductRequest request)
    {
        lock (_lock)
        {
            if (!_products.ContainsKey(id)) return false;
            _products[id] = ToProduct(id, request);
            return true;
        }
    }

    public bool Delete(int id)
    {
        lock (_lock) return _products.Remove(id);
    }

    private static Product ToProduct(int id, ProductRequest r) =>
        new() { Id = id, ProductName = r.Name, Price = r.Price, Quantity = r.Quantity };
}
