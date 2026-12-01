using Microsoft.AspNetCore.SignalR;
using SignalRLiveDashboard.Hubs;
using SignalRLiveDashboard.Models;

namespace SignalRLiveDashboard.Services;

public interface IMeterUpdatePublisher
{
    Task PublishPingAsync(PingStatusUpdated update);
    Task PublishCommandAsync(CommandStatusUpdated update);
}

public sealed class MeterUpdatePublisher : IMeterUpdatePublisher
{
    private readonly IHubContext<MonitoringHub, IDashboardClient> _hubContext;

    public MeterUpdatePublisher(IHubContext<MonitoringHub, IDashboardClient> hubContext)
    {
        _hubContext = hubContext;
    }

    public Task PublishPingAsync(PingStatusUpdated update)
    {
        var group = MonitoringHub.GetMeterGroup(update.MeterId);
        return _hubContext.Clients.Group(group).PingStatusUpdated(update);
    }

    public Task PublishCommandAsync(CommandStatusUpdated update)
    {
        var group = MonitoringHub.GetMeterGroup(update.MeterId);
        return _hubContext.Clients.Group(group).CommandStatusUpdated(update);
    }
}
