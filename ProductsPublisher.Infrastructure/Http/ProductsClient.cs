using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.Options;
using ProductsPublisher.Application.Services;
using ProductsPublisher.Infrastructure.Config;
using Shared.Contracts.Products;

namespace ProductsPublisher.Infrastructure.Http;

public class ProductsClient : IProductsClient
{
    private readonly HttpClient _http;
    private readonly ProductsApiOptions _opts;

    public ProductsClient(HttpClient http, IOptions<ProductsApiOptions> options)
    {
        _http = http;
        _opts = options.Value;
    }

    public async IAsyncEnumerable<ProductItemDto> GetAllProductsAsync(string bearerToken, [EnumeratorCancellation] CancellationToken ct = default)
    {
        int page = 1;
        int pageSize = _opts.PageSize;
        int total = int.MaxValue;
        int yielded = 0;

        while (yielded < total)
        {
            var req = new HttpRequestMessage(HttpMethod.Get, $"api/products?page={page}&pageSize={pageSize}");
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);

            var resp = await _http.SendAsync(req, ct);
            resp.EnsureSuccessStatusCode();

            var pageData = await resp.Content.ReadFromJsonAsync<PagedResponse<ProductItemDto>>(cancellationToken: ct)
                           ?? throw new InvalidOperationException("Respuesta de ProductsApi inv�lida.");

            total = pageData.Total;
            foreach (var item in pageData.Items)
            {
                yield return item;
                yielded++;
            }

            page++;
            if (pageData.Items.Count == 0) break;
        }
    }
}
