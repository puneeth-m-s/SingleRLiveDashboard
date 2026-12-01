# Smart Meter Live Dashboard

This ASP.NET Core application demonstrates real-time meter monitoring with SignalR.

## Run

```powershell
cd C:\dotnetpractice\Chapter-22\SignalRLiveDashboard
dotnet run --launch-profile http
```

Open http://localhost:5159. The dashboard connects to the hub at `/hubs/monitoring`.

## Test

1. Open two browser tabs.
2. Join tab A to meter `101` and tab B to meter `202`.
3. Use the dashboard buttons to publish online or offline ping updates.
4. Run successful or failed command lifecycles.
5. Verify that each dashboard receives updates only for its subscribed meter group.
6. Leave a group and publish another update to confirm delivery stops.

The REST endpoints are:

- `POST /api/ping`
- `POST /api/command`
- `POST /api/command/lifecycle`

Example ping request:

```json
{
  "meterId": "101",
  "status": "Online",
  "responseTimeMs": 42,
  "message": "Meter responded successfully"
}
```

## Scale-out and backplane

With one server, all group memberships and connections are known to that server. Across multiple application instances, a client connected to instance A may belong to a group that is also known to instance B, but a message sent to the group by instance B is not automatically forwarded to instance A's local connections.

A Redis backplane subscribes every application instance to a shared message channel. The flow is:

`Dashboard client -> server instance -> Redis backplane -> all server instances -> their connected clients`

For Redis, add `Microsoft.AspNetCore.SignalR.StackExchangeRedis`, configure the Redis connection, and register the backplane when services are created:

```csharp
builder.Services.AddSignalR()
    .AddStackExchangeRedis(builder.Configuration["Redis:ConnectionString"]!,
        options => options.Configuration.ChannelPrefix = "MeterDashboard");
```

Adding resources to one server is vertical scaling. A backplane enables horizontal scale-out: multiple server instances share SignalR messages and distribute connections among them.
