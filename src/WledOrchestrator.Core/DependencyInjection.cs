using Microsoft.Extensions.DependencyInjection;
using WledOrchestrator.Core.Persistence;
using WledOrchestrator.Core.Realtime;
using WledOrchestrator.Core.Services;
using WledOrchestrator.Core.Timeline;

namespace WledOrchestrator.Core;

public static class DependencyInjection
{
    public static IServiceCollection AddWledOrchestratorCore(this IServiceCollection services)
    {
        services.AddSingleton<IAppStoragePathProvider, AppStoragePathProvider>();
        services.AddSingleton<IAppConfigurationStore, AppConfigurationStore>();
        services.AddSingleton<IAppConfigurationService, AppConfigurationService>();

        services.AddHttpClient<IWledApiClient, WledApiClient>();

        services.AddSingleton<IRoomControlService, RoomControlService>();
        services.AddSingleton<IRoomLayoutService, RoomLayoutService>();
        services.AddSingleton<IRoomCanvasMapper, RoomCanvasMapper>();
        services.AddSingleton<IRealtimeOutputService, RealtimeOutputService>();
        services.AddSingleton<ITimelineRenderer, TimelineRenderer>();
        services.AddSingleton<ITimelinePlaybackService, TimelinePlaybackService>();

        services.AddSingleton<IWledRealtimeProtocol, UdpRealtimeProtocol>();
        services.AddSingleton<IWledRealtimeProtocol, DdpRealtimeProtocol>();
        services.AddSingleton<IWledRealtimeProtocol, E131RealtimeProtocol>();

        services.AddSingleton<WledPollingService>();
        services.AddSingleton<IWledPollingService>(sp => sp.GetRequiredService<WledPollingService>());
        services.AddSingleton<Microsoft.Extensions.Hosting.IHostedService>(sp => sp.GetRequiredService<WledPollingService>());

        return services;
    }
}
