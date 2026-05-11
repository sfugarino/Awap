using MediatR;
using Wap.Application.DTOs;
using Wap.Application.Interfaces;
using Wap.Core.Entities;

namespace Wap.Application.Queries.Products;

/// <summary>
/// Query to get a product by ID.
/// </summary>
public record GetProductQuery(long Id) : IRequest<ProductResponse?>;

/// <summary>
/// Handler for GetProductQuery.
/// </summary>
public class GetProductQueryHandler : IRequestHandler<GetProductQuery, ProductResponse?>
{
    private readonly IProductRepository _repository;

    public GetProductQueryHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<ProductResponse?> Handle(GetProductQuery query, CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(query.Id, cancellationToken);
        if (product is null)
            return null;

        return new ProductResponse
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            StockQuantity = product.StockQuantity,
            IsActive = product.IsActive,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };
    }
}
