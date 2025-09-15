using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Shared.Contracts.Products;   // <- ProductItemDto
using Shared.Contracts.Messages;   // <- ProductPublishedMessage

namespace ProductsPublisher.Application.Services;

public interface IAuthClient
{
    Task<string> GetTokenAsync(CancellationToken ct = default);
}

public interface IProductsClient
{
    // Devuelve todos los productos paginados como stream
    IAsyncEnumerable<ProductItemDto> GetAllProductsAsync(string bearerToken, CancellationToken ct = default);
}


