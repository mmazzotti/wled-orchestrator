namespace WledOrchestrator.Core.Persistence;

public interface IJsonFileRepository<T>
{
    Task<T> LoadAsync(CancellationToken cancellationToken = default);
    Task SaveAsync(T data, CancellationToken cancellationToken = default);
}

public sealed class JsonFileRepository<T> : IJsonFileRepository<T> where T : class, new()
{
    private readonly string _path;
    private readonly JsonSerializerOptions _options;

    public JsonFileRepository(IAppStoragePathProvider pathProvider, string relativePath, JsonSerializerOptions? options = null)
    {
        _path = pathProvider.GetFilePath(relativePath);
        _options = options ?? new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true,
            Converters = { new JsonStringEnumConverter() }
        };
    }

    public async Task<T> LoadAsync(CancellationToken cancellationToken = default)
    {
        if (!File.Exists(_path))
        {
            return new T();
        }

        await using var stream = File.OpenRead(_path);
        var result = await JsonSerializer.DeserializeAsync<T>(stream, _options, cancellationToken);
        return result ?? new T();
    }

    public async Task SaveAsync(T data, CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
        await using var stream = File.Create(_path);
        await JsonSerializer.SerializeAsync(stream, data, _options, cancellationToken);
    }
}
