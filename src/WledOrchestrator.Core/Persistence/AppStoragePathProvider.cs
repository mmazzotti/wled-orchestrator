namespace WledOrchestrator.Core.Persistence;

public interface IAppStoragePathProvider
{
    string BasePath { get; }
    string GetFilePath(string relativeName);
}

public sealed class AppStoragePathProvider : IAppStoragePathProvider
{
    public string BasePath { get; }

    public AppStoragePathProvider(string? appFolderName = null)
    {
        var root = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        if (string.IsNullOrWhiteSpace(root))
        {
            root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".config");
        }

        appFolderName ??= "WledOrchestrator";
        BasePath = Path.Combine(root, appFolderName);
        Directory.CreateDirectory(BasePath);
    }

    public string GetFilePath(string relativeName) => Path.Combine(BasePath, relativeName);
}
