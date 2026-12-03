using Microsoft.AspNetCore.SignalR.Client;

namespace MeshLink.Dashboard.Services;

public class LiveUpdateService(
    IConfiguration configuration) : IAsyncDisposable
{
    private HubConnection? connection;

    public event Func<Guid, Task>? DeviceUpdated;
    public event Func<Task>? DevicesChanged;
    public event Func<Guid, Task>? ConfigurationUpdated;
    public event Func<Task>? PairingChanged;

    public bool IsConnected =>
        connection?.State == HubConnectionState.Connected;

    public async Task StartAsync()
    {
        if (connection != null)
            return;

        var baseUrl = new Uri(
            configuration["MeshLink:BaseUrl"]!);

        connection = new HubConnectionBuilder()
            .WithUrl(new Uri(baseUrl, "hubs/devices"))
            .WithAutomaticReconnect()
            .Build();

        connection.On<Guid>(
            "DeviceUpdated",
            async uid =>
            {
                if (DeviceUpdated != null)
                    await DeviceUpdated.Invoke(uid);
            });

        connection.On(
            "DevicesChanged",
            async () =>
            {
                if (DevicesChanged != null)
                    await DevicesChanged.Invoke();
            });

        connection.On<Guid>(
            "ConfigurationUpdated",
            async uid =>
            {
                if (ConfigurationUpdated != null)
                    await ConfigurationUpdated.Invoke(uid);
            });

        connection.On(
            "PairingChanged",
            async () =>
            {
                if (PairingChanged != null)
                    await PairingChanged.Invoke();
            });

        connection.Reconnected += async _ =>
        {
            if (DevicesChanged != null)
                await DevicesChanged.Invoke();

            if (PairingChanged != null)
                await PairingChanged.Invoke();
        };

        try
        {
            await connection.StartAsync();
        }
        catch
        {
            await connection.DisposeAsync();
            connection = null;

            throw;
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (connection != null)
        {
            await connection.DisposeAsync();
            connection = null;
        }
    }
}