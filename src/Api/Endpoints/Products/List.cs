using FastEndpoints;
using Wap.Application.DTOs;
using Wap.Application.Interfaces;

namespace Wap.Api.Endpoints.Products;

public class List : EndpointWithoutRequest<PaginatedProductsResponse>
{
    private readonly IProductRepository _repository;
    private readonly ILogger<List> _logger;

    public List(IProductRepository repository, ILogger<List> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public override void Configure()
    {
        Get("/api/products");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "List all products with pagination.";
            s.Description = "Returns a paginated list of all products in the system.";
        });
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var pageNumber = Query<int?>("pageNumber") ?? 1;
        var pageSize = Query<int?>("pageSize") ?? 10;

        var products = await _repository.GetPagedAsync(pageNumber, pageSize, ct);
        var totalCount = (await _repository.GetAllAsync(ct)).Count();

        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        var productResponses = products.Select(p => new ProductResponse
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            StockQuantity = p.StockQuantity,
            IsActive = p.IsActive,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt
        });

        await Send.OkAsync(new PaginatedProductsResponse
        {
            Products = productResponses,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        });
    }
}
