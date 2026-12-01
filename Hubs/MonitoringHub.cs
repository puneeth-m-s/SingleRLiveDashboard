using Microsoft.AspNetCore.SignalR;

namespace SignalRLiveDashboard.Hubs;

public sealed class MonitoringHub : Hub<IDashboardClient>
{
    private readonly ILogger<MonitoringHub> _logger;

    public MonitoringHub(ILogger<MonitoringHub> logger)
    {
        _logger = logger;
    }

    public const string MeterGroupPrefix = "meter-";

    public async Task JoinMeterGroup(string meterId)
    {
        if (string.IsNullOrWhiteSpace(meterId))
        {
            throw new HubException("Meter ID is required.");
        }

        var normalizedMeterId = meterId.Trim();
        await Groups.AddToGroupAsync(Context.ConnectionId, GetMeterGroup(normalizedMeterId));
        _logger.LogInformation("Connection {ConnectionId} joined meter group {Group}", Context.ConnectionId, GetMeterGroup(normalizedMeterId));
    }

    public async Task LeaveMeterGroup(string meterId)
    {
        if (string.IsNullOrWhiteSpace(meterId))
        {
            throw new HubException("Meter ID is required.");
        }

        var normalizedMeterId = meterId.Trim();
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, GetMeterGroup(normalizedMeterId));
        _logger.LogInformation("Connection {ConnectionId} left meter group {Group}", Context.ConnectionId, GetMeterGroup(normalizedMeterId));
    }

    public static string GetMeterGroup(string meterId) => $"{MeterGroupPrefix}{meterId}";

    public override Task OnConnectedAsync()
    {
        _logger.LogInformation("Dashboard connected: {ConnectionId}", Context.ConnectionId);
        return base.OnConnectedAsync();
    }

    public override Task OnDisconnectedAsync(Exception? exception)
    {
        if (exception is null)
        {
            _logger.LogInformation("Dashboard disconnected: {ConnectionId}", Context.ConnectionId);
        }
        else
        {
            _logger.LogWarning(exception, "Dashboard disconnected with an error: {ConnectionId}", Context.ConnectionId);
        }

        return base.OnDisconnectedAsync(exception);
    }
}
