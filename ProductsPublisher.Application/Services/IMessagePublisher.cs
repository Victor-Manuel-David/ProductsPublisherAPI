using Shared.Contracts.Messages;

namespace ProductsPublisher.Application.Services;

public interface IMessagePublisher
{
    Task<int> PublishAsync(IEnumerable<ProductPublishedMessage> messages, string correlationId, CancellationToken ct = default);
}
