using FastEndpoints;
using MediatR;
using Wap.Application.Commands.Products;
using Wap.Application.DTOs;

namespace Wap.Api.Endpoints.Products;

public class Create : Endpoint<CreateProductRequest, ProductResponse>
{
    private readonly IMediator _mediator;
    private readonly ILogger<Create> _logger;

    public Create(IMediator mediator, ILogger<Create> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public override void Configure()
    {
        Post("/api/products");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Create a new product.";
            s.Description = "Creates a new product with the provided details.";
        });
    }

    public override async Task HandleAsync(CreateProductRequest req, CancellationToken ct)
    {
        var command = new CreateProductCommand(req.Name, req.Description, req.Price, req.StockQuantity);
        var id = await _mediator.Send(command, ct);

        var response = new ProductResponse
        {
            Id = id,
            Name = req.Name,
            Description = req.Description,
            Price = req.Price,
            StockQuantity = req.StockQuantity,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = null
        };

        await Send.OkAsync(response, ct);
        
    }
}
