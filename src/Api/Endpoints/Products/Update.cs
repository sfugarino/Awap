using FastEndpoints;
using MediatR;
using Wap.Application.Commands.Products;
using Wap.Application.DTOs;

namespace Wap.Api.Endpoints.Products;

public class Update : Endpoint<UpdateProductRequest, ProductResponse>
{
    private readonly IMediator _mediator;
    private readonly ILogger<Update> _logger;

    public Update(IMediator mediator, ILogger<Update> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public override void Configure()
    {
        Put("/api/products/{Id}");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Update an existing product.";
            s.Description = "Updates the details of an existing product by its ID.";
        });
    }

    public override async Task HandleAsync(UpdateProductRequest req, CancellationToken ct)
    {
        var command = new UpdateProductCommand(req.Id, req.Name, req.Description, req.Price, req.StockQuantity);
        await _mediator.Send(command, ct);

        var response = new ProductResponse
        {
            Id = req.Id,
            Name = req.Name,
            Description = req.Description,
            Price = req.Price,
            StockQuantity = req.StockQuantity,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await Send.OkAsync(response, ct);
    }
}
