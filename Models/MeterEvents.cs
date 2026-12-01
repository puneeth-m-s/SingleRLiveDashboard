namespace SignalRLiveDashboard.Models;

public sealed record PingStatusUpdated(
    string MeterId,
    string Status,
    int? ResponseTimeMs,
    DateTimeOffset Timestamp,
    string? Message);

public sealed record CommandStatusUpdated(
    string CommandId,
    string MeterId,
    string Status,
    DateTimeOffset Timestamp,
    string? Details);

public sealed record PingRequest(
    string MeterId,
    string Status,
    int? ResponseTimeMs,
    string? Message);

public sealed record CommandRequest(
    string CommandId,
    string MeterId,
    string Status,
    string? Details);

public sealed record LifecycleRequest(
    string MeterId,
    string CommandId,
    bool Failed = false,
    int DelayMs = 700);
