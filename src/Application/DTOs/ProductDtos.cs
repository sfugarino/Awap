namespace Wap.Application.DTOs;

/// <summary>
/// DTO for creating a new product.
/// </summary>
public record CreateProductRequest
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
}

/// <summary>
/// DTO for updating an existing product.
/// </summary>
public record UpdateProductRequest
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
}

/// <summary>
/// DTO for getting a product by ID.
/// </summary>
public record GetProductRequest
{
    public int Id { get; set; }
}

/// <summary>
/// DTO for the product response.
/// </summary>
public record ProductResponse
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

/// <summary>
/// DTO for listing products with pagination.
/// </summary>
public record PaginatedProductsResponse
{
    public IEnumerable<ProductResponse> Products { get; set; } = Enumerable.Empty<ProductResponse>();
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
}
