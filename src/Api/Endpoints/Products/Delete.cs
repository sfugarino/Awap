using FastEndpoints;
using Wap.Application.Interfaces;

namespace Wap.Api.Endpoints.Products;

public class Delete : EndpointWithoutRequest
{
    private readonly IProductRepository _repository;
    private readonly IDbContext _dbContext;
    private readonly ILogger<Delete> _logger;

    public Delete(IProductRepository repository, IDbContext dbContext, ILogger<Delete> logger)
    {
        _repository = repository;
        _dbContext = dbContext;
        _logger = logger;
    }

    public override void Configure()
    {
        Delete("/api/products/{Id}");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Delete a product by ID.";
            s.Description = "Permanently removes a product from the system.";
        });
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var id = Query<int>("Id");

        if (!await _repository.ExistsAsync(id, ct))
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        await _repository.DeleteAsync(id, ct);
        await _dbContext.SaveChangesAsync(ct);

        await Send.NoContentAsync(ct);
    }
}
