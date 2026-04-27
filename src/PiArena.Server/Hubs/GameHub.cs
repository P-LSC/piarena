using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Options;
using PiArena.Server.Game.Config;

namespace PiArena.Server.Hubs;                                                                                                                    

/// <summary>Hub managing real-time game connections.</summary>                                                                                   
public class GameHub(IOptions<GameSettings> options) : Hub
{
    private readonly GameSettings _settings = options.Value;
    public override async Task OnConnectedAsync()
    {
        await Clients.Caller.SendAsync("Connected", $"Tick Rate {_settings.TickRateMs}ms");
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await base.OnDisconnectedAsync(exception);
    }
}
