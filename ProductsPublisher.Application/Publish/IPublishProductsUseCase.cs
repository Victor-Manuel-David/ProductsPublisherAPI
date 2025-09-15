namespace ProductsPublisher.Application.Publish;

public interface IPublishProductsUseCase
{
    Task<PublishSummary> ExecuteAsync(CancellationToken ct = default);
}

public record PublishSummary(string CorrelationId, int Published, int Total);
