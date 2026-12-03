using AutomationService.Models;

namespace AutomationService.Services;

public class ProductRepository
{
    private readonly List<Product> _products = [];
    private readonly object _lock = new();

    public Product Add(string url, string name)
    {
        var product = new Product { Url = url, Name = name };
        lock (_lock)
        {
            _products.Add(product);
        }
        return product;
    }

    public List<Product> GetAll()
    {
        lock (_lock)
        {
            return [.. _products];
        }
    }

    public Product? GetById(Guid id)
    {
        lock (_lock)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }
    }

    public void UpdatePrice(Guid id, decimal price)
    {
        lock (_lock)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product is null) return;

            product.CurrentPrice = price;
            product.LastChecked = DateTime.UtcNow;
            product.PriceHistory.Add(new PriceRecord { Price = price });
        }
    }
}