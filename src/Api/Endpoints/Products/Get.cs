using FastEndpoints;
using MediatR;
using Wap.Application.DTOs;
using Wap.Application.Queries.Products;

namespace Wap.Api.Endpoints.Products;

public class Get : Endpoint<GetProductRequest, ProductResponse?>
{
    private readonly IMediator _mediator;
    private readonly ILogger<Get> _logger;

    public Get(IMediator mediator, ILogger<Get> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public override void Configure()
    {
        Get("/api/products/{Id}");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Get a product by ID.";
            s.Description = "Retrieves a single product by its unique identifier.";
        });
    }

    public override async Task HandleAsync(GetProductRequest req, CancellationToken ct)
    {
        var query = new GetProductQuery(req.Id);
        var product = await _mediator.Send(query, ct);

        if (product is null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        await Send.OkAsync(product, ct);
    }
}
