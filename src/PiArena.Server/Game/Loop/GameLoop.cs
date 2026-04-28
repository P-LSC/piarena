using Microsoft.Extensions.Options;
using PiArena.Server.Game.Config;
using PiArena.Server.Game.Entities;
using PiServer.Server.Game.Entities;

namespace PiArena.Server.Game.Loop;

/// <summary>Fixed-rate server tick loop. Advances game state every TickRateMs.</summary>
public class GameLoop(IOptions<GameSettings> options) : BackgroundService
{
    private readonly GameSettings _settings = options.Value;
    private GameSession? _session;
    protected override async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        _session = CreateTestSession();

        while (!cancellationToken.IsCancellationRequested)
        {
            Tick();
            await Task.Delay(_settings.TickRateMs, cancellationToken);
        }
    }


    private void Tick()
    {
        if (_session is null || _session.isFinished) return;
        _session.Tick();
    }

    private GameSession CreateTestSession()
    {
        var bikes = new Dictionary<string, Bike>
        {
            ["p1"] = new Bike("p1", 10, 10, Direction.Right),
            ["p2"] = new Bike("p2", 30, 30, Direction.Left)
        };

        var trails = new Dictionary<string, Trail>
        {
            ["p1"] = new Trail("p1", []),
            ["p2"] = new Trail("p2", []),
        };

        var arena = new Arena(40, 40, bikes, trails);
        return new GameSession(arena);
    }
};
