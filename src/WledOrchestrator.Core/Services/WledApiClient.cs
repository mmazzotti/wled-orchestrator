using System.Net.Http;
using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using WledOrchestrator.Core.Models.Wled;

namespace WledOrchestrator.Core.Services;

public interface IWledApiClient
{
    Task<WledInfo?> GetInfoAsync(WledInstance instance, CancellationToken cancellationToken = default);
    Task<WledState?> GetStateAsync(WledInstance instance, CancellationToken cancellationToken = default);
    Task SetStateAsync(WledInstance instance, WledStateUpdate update, CancellationToken cancellationToken = default);
    Task<bool> PingAsync(WledInstance instance, CancellationToken cancellationToken = default);
}

public sealed class WledApiClient : IWledApiClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<WledApiClient>? _logger;
    private readonly JsonSerializerOptions _serializerOptions = new(JsonSerializerDefaults.Web);

    public WledApiClient(HttpClient httpClient, ILogger<WledApiClient>? logger = null)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<WledInfo?> GetInfoAsync(WledInstance instance, CancellationToken cancellationToken = default)
        => await SendGetAsync<WledInfo>(instance, "/json/info", cancellationToken);

    public async Task<WledState?> GetStateAsync(WledInstance instance, CancellationToken cancellationToken = default)
        => await SendGetAsync<WledState>(instance, "/json/state", cancellationToken);

    public async Task SetStateAsync(WledInstance instance, WledStateUpdate update, CancellationToken cancellationToken = default)
    {
        var uri = BuildUri(instance, "/json/state");
        using var response = await _httpClient.PostAsJsonAsync(uri, update, _serializerOptions, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task<bool> PingAsync(WledInstance instance, CancellationToken cancellationToken = default)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, BuildUri(instance, "/json/info"));
            using var response = await _httpClient.SendAsync(request, cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger?.LogWarning(ex, "Failed to ping WLED {Name}", instance.Name);
            return false;
        }
    }

    private async Task<T?> SendGetAsync<T>(WledInstance instance, string path, CancellationToken cancellationToken)
    {
        var uri = BuildUri(instance, path);
        using var request = new HttpRequestMessage(HttpMethod.Get, uri);
        using var response = await _httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();
        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        return await JsonSerializer.DeserializeAsync<T>(stream, _serializerOptions, cancellationToken);
    }

    private static Uri BuildUri(WledInstance instance, string path)
    {
        var builder = new UriBuilder("http", instance.HostnameOrIp, instance.HttpPort, path);
        return builder.Uri;
    }
}
