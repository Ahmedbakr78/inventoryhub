using InventoryHub.Models;

namespace InventoryHub.Services;

/// <summary>Thread-safe in-memory product store with search and pagination.</summary>
public class ProductService
{
    private readonly List<Product> _products = new()
    {
        new Product { Id = 1, Name = "Laptop", Price = 1299.99m, Stock = 12, Category = "Electronics" },
        new Product { Id = 2, Name = "Desk Chair", Price = 249.50m, Stock = 30, Category = "Furniture" },
        new Product { Id = 3, Name = "Coffee Mug", Price = 8.75m, Stock = 120, Category = "Kitchen" },
        new Product { Id = 4, Name = "Monitor", Price = 399.00m, Stock = 18, Category = "Electronics" },
        new Product { Id = 5, Name = "Notebook", Price = 3.20m, Stock = 400, Category = "Stationery" },
    };

    private readonly object _lock = new();
    private int _nextId = 6;

    public (IReadOnlyList<Product> Items, int Total) Query(string? search, int page, int pageSize)
    {
        lock (_lock)
        {
            IEnumerable<Product> query = _products;
            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim();
                query = query.Where(p =>
                    p.Name.Contains(s, StringComparison.OrdinalIgnoreCase) ||
                    p.Category.Contains(s, StringComparison.OrdinalIgnoreCase));
            }
            var total = query.Count();
            var items = query
                .OrderBy(p => p.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();
            return (items, total);
        }
    }

    public Product? Get(int id)
    {
        lock (_lock)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }
    }

    public Product Add(ProductInput input)
    {
        lock (_lock)
        {
            var product = new Product
            {
                Id = _nextId++,
                Name = input.Name.Trim(),
                Price = input.Price,
                Stock = input.Stock,
                Category = string.IsNullOrWhiteSpace(input.Category) ? "General" : input.Category.Trim(),
                UpdatedAt = DateTime.UtcNow,
            };
            _products.Add(product);
            return product;
        }
    }

    public Product? Update(int id, ProductInput input)
    {
        lock (_lock)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product is null) return null;
            product.Name = input.Name.Trim();
            product.Price = input.Price;
            product.Stock = input.Stock;
            product.Category = string.IsNullOrWhiteSpace(input.Category) ? "General" : input.Category.Trim();
            product.UpdatedAt = DateTime.UtcNow;
            return product;
        }
    }

    public bool Delete(int id)
    {
        lock (_lock)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            return product is not null && _products.Remove(product);
        }
    }

    /// <summary>Version stamp for ETag / cache validation.</summary>
    public string ETag()
    {
        lock (_lock)
        {
            var latest = _products.Count == 0 ? 0 : _products.Max(p => p.UpdatedAt.Ticks);
            return $"\"{_products.Count}-{latest}\"";
        }
    }
}
