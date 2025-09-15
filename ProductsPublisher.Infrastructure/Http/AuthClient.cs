using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using ProductsPublisher.Application.Services;
using ProductsPublisher.Infrastructure.Config;
using Shared.Contracts.Login;

namespace ProductsPublisher.Infrastructure.Http;

public class AuthClient : IAuthClient
{
    private readonly HttpClient _http;
    private readonly AuthServerOptions _opts;

    public AuthClient(HttpClient http, IOptions<AuthServerOptions> options)
    {
        _http = http;
        _opts = options.Value;
    }

    public async Task<string> GetTokenAsync(CancellationToken ct = default)
    {
        var resp = await _http.PostAsJsonAsync("auth/login",
            new LoginRequest(_opts.Username, _opts.Password),
            ct);

        resp.EnsureSuccessStatusCode();
        var data = await resp.Content.ReadFromJsonAsync<LoginResponse>(cancellationToken: ct);
        if (data is null || string.IsNullOrWhiteSpace(data.Access_Token))
            throw new InvalidOperationException("No se obtuvo access_token del AuthServer.");

        return data.Access_Token;
    }
}
