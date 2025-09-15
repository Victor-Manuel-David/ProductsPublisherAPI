namespace ProductsPublisher.Infrastructure.Config;

public class AuthServerOptions
{
    public string BaseUrl { get; set; } = default!;
    public string Username { get; set; } = default!;
    public string Password { get; set; } = default!;
}

public class ProductsApiOptions
{
    public string BaseUrl { get; set; } = default!;
    public int PageSize { get; set; } = 50;
}

public class ServiceBusOptions
{
    public string ConnectionString { get; set; } = default!;
    public string QueueName { get; set; } = "products-queue";
}
