using SignalRLiveDashboard.Hubs;
using SignalRLiveDashboard.Models;
using SignalRLiveDashboard.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSignalR();
builder.Services.AddSingleton<IMeterUpdatePublisher, MeterUpdatePublisher>();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapHub<MonitoringHub>("/hubs/monitoring");

app.MapPost("/api/ping", async (PingRequest request, IMeterUpdatePublisher publisher) =>
{
    var update = new PingStatusUpdated(
        request.MeterId,
        request.Status,
        request.ResponseTimeMs,
        DateTimeOffset.UtcNow,
        request.Message);

    await publisher.PublishPingAsync(update);
    return Results.Ok(update);
});

app.MapPost("/api/command", async (CommandRequest request, IMeterUpdatePublisher publisher) =>
{
    var update = new CommandStatusUpdated(
        request.CommandId,
        request.MeterId,
        request.Status,
        DateTimeOffset.UtcNow,
        request.Details);

    await publisher.PublishCommandAsync(update);
    return Results.Ok(update);
});

app.MapPost("/api/command/lifecycle", async (LifecycleRequest request, IMeterUpdatePublisher publisher, CancellationToken cancellationToken) =>
{
    var statuses = request.Failed
        ? new[] { "Queued", "Processing", "Failed" }
        : new[] { "Queued", "Processing", "Completed" };

    foreach (var status in statuses)
    {
        await publisher.PublishCommandAsync(new CommandStatusUpdated(
            request.CommandId,
            request.MeterId,
            status,
            DateTimeOffset.UtcNow,
            status == "Failed" ? "The command failed during processing." : null));

        if (status != statuses[^1])
        {
            await Task.Delay(request.DelayMs, cancellationToken);
        }
    }

    return Results.Accepted();
});

app.Run();
