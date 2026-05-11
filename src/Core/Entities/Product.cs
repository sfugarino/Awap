using Wap.Core.Events;

namespace Wap.Core.Entities;

/// <summary>
/// Domain entity representing a Product.
/// This is a sample entity to demonstrate the domain model.
/// </summary>
public class Product : Entity
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public int StockQuantity { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private Product()
    {
        // Parameterless constructor for EF Core
    }

    public Product(string name, string description, decimal price, int stockQuantity)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Description = description ?? throw new ArgumentNullException(nameof(description));
        Price = price <= 0 ? throw new ArgumentException("Price must be greater than zero.", nameof(price)) : price;
        StockQuantity = stockQuantity < 0 ? throw new ArgumentException("Stock quantity cannot be negative.", nameof(stockQuantity)) : stockQuantity;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;

        AddDomainEvent(new ProductCreatedDomainEvent(this));
    }

    public void Update(string name, string description, decimal price, int stockQuantity)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Description = description ?? throw new ArgumentNullException(nameof(description));
        Price = price <= 0 ? throw new ArgumentException("Price must be greater than zero.", nameof(price)) : price;
        StockQuantity = stockQuantity < 0 ? throw new ArgumentException("Stock quantity cannot be negative.", nameof(stockQuantity)) : stockQuantity;
        UpdatedAt = DateTime.UtcNow;

        AddDomainEvent(new ProductUpdatedDomainEvent(this));
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
        AddDomainEvent(new ProductDeactivatedDomainEvent(this));
    }

    public void Restock(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Restock quantity must be greater than zero.", nameof(quantity));

        StockQuantity += quantity;
        UpdatedAt = DateTime.UtcNow;
    }
}
