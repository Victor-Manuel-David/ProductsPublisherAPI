using System.Text.Json;
using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Configuration;
using ProductsPublisher.Application.Services;
using Shared.Contracts.Messages;

namespace ProductsPublisher.Infrastructure.Messaging;

public class ServiceBusPublisher : IMessagePublisher, IAsyncDisposable
{
    private readonly ServiceBusSender _sender;

    public ServiceBusPublisher(ServiceBusClient client, IConfiguration cfg)
    {
        _sender = client.CreateSender(cfg["ServiceBus:QueueName"]);
    }

    public async Task<int> PublishAsync(IEnumerable<ProductPublishedMessage> messages, string correlationId, CancellationToken ct = default)
    {
        int count = 0;
        foreach (var m in messages)
        {
            var msg = new ServiceBusMessage(JsonSerializer.Serialize(m))
            {
                MessageId = m.ExternalId,       // estable
                CorrelationId = correlationId,
                ContentType = "application/json"
            };
            msg.ApplicationProperties["source"] = m.Source;
            msg.ApplicationProperties["externalId"] = m.ExternalId;

            await _sender.SendMessageAsync(msg, ct);
            count++;
        }
        return count;
    }

    public ValueTask DisposeAsync() => _sender.DisposeAsync();
}
