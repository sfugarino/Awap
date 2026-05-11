using MediatR;
using Wap.Application.Interfaces;
using Wap.Core.Entities;
using Wap.Core.Exceptions;

namespace Wap.Application.Commands.Products;

/// <summary>
/// Command to update an existing product.
/// </summary>
public record UpdateProductCommand(
    long Id,
    string Name,
    string Description,
    decimal Price,
    int StockQuantity) : IRequest;

/// <summary>
/// Handler for UpdateProductCommand.
/// </summary>
public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand>
{
    private readonly IProductRepository _repository;
    private readonly IDbContext _dbContext;

    public UpdateProductCommandHandler(IProductRepository repository, IDbContext dbContext)
    {
        _repository = repository;
        _dbContext = dbContext;
    }

    public async Task Handle(UpdateProductCommand command, CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Product), command.Id);

        product.Update(command.Name, command.Description, command.Price, command.StockQuantity);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
