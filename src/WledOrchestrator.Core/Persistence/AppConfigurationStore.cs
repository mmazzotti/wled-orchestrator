namespace WledOrchestrator.Core.Persistence;

public interface IAppConfigurationStore
{
    Task<AppConfiguration> LoadAsync(CancellationToken cancellationToken = default);
    Task SaveAsync(AppConfiguration configuration, CancellationToken cancellationToken = default);
}

public sealed class AppConfigurationStore : IAppConfigurationStore
{
    private readonly IJsonFileRepository<AppConfiguration> _repository;

    public AppConfigurationStore(IAppStoragePathProvider pathProvider)
    {
        _repository = new JsonFileRepository<AppConfiguration>(pathProvider, "config.json");
    }

    public Task<AppConfiguration> LoadAsync(CancellationToken cancellationToken = default)
        => _repository.LoadAsync(cancellationToken);

    public Task SaveAsync(AppConfiguration configuration, CancellationToken cancellationToken = default)
        => _repository.SaveAsync(configuration, cancellationToken);
}
