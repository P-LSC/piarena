using Microsoft.Extensions.Options;
using PiArena.Server.Game.Config;

namespace PiArena.Server.Game.Loop;

/// <summary>Fixed-rate server tick loop. Advances game state every TickRateMs.</summary>
public class GameLoop(IOptions<GameSettings> options) : BackgroundService
{
    private readonly GameSettings _settings = options.Value;
    protected override async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            Tick();
            await Task.Delay(_settings.TickRateMs, cancellationToken);
        }
    }


    private void Tick()
    {
        // game state goes here
    }
};
