using MediatR;
using Wap.Application.Interfaces;
using Wap.Core.Entities;

namespace Wap.Application.Commands.Products;

/// <summary>
/// Command to create a new product.
/// </summary>
public record CreateProductCommand(
    string Name,
    string Description,
    decimal Price,
    int StockQuantity) : IRequest<long>;

/// <summary>
/// Handler for CreateProductCommand.
/// </summary>
public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, long>
{
    private readonly IProductRepository _repository;
    private readonly IDbContext _dbContext;

    public CreateProductCommandHandler(IProductRepository repository, IDbContext dbContext)
    {
        _repository = repository;
        _dbContext = dbContext;
    }

    public async Task<long> Handle(CreateProductCommand command, CancellationToken cancellationToken)
    {
        var product = new Product(
            command.Name,
            command.Description,
            command.Price,
            command.StockQuantity);

        await _repository.AddAsync(product, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return product.Id;
    }
}
