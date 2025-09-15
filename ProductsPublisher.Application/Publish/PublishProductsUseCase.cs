using ProductsPublisher.Application.Services;
using Shared.Contracts.Messages;

namespace ProductsPublisher.Application.Publish;

public class PublishProductsUseCase : IPublishProductsUseCase
{
    private readonly IAuthClient _auth;
    private readonly IProductsClient _products;
    private readonly IMessagePublisher _publisher;

    public PublishProductsUseCase(IAuthClient auth, IProductsClient products, IMessagePublisher publisher)
    {
        _auth = auth;
        _products = products;
        _publisher = publisher;
    }

    public async Task<PublishSummary> ExecuteAsync(CancellationToken ct = default)
    {
        var correlationId = Guid.NewGuid().ToString("D");
        var token = await _auth.GetTokenAsync(ct);

        var list = new List<ProductPublishedMessage>();
        await foreach (var p in _products.GetAllProductsAsync(token, ct))
        {
            list.Add(new ProductPublishedMessage(
                p.ExternalId,
                p.Name,
                p.Price,
                p.Currency,
                DateTime.UtcNow,
                correlationId,
                "ProductsApi:/api/products"));
        }

        var published = await _publisher.PublishAsync(list, correlationId, ct);
        return new PublishSummary(correlationId, published, list.Count);
    }
}
