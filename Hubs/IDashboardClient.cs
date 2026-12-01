using SignalRLiveDashboard.Models;

namespace SignalRLiveDashboard.Hubs;

public interface IDashboardClient
{
    Task PingStatusUpdated(PingStatusUpdated update);
    Task CommandStatusUpdated(CommandStatusUpdated update);
}
