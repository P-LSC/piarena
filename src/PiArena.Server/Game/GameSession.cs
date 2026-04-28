using System.Runtime.InteropServices;
using PiArena.Server.Game.Entities;
using PiServer.Server.Game.Entities;

namespace PiArena.Server.Game;

/// <summary>A single match instance. Owns arena state and advances it each tick.</summary>
public class GameSession
{
    public Arena Arena{get; private set;}
    public bool isFinished{get; private set;}

    public GameSession(Arena arena)
    {
        Arena = arena;
    }

    public void Tick()
    {
        if(isFinished) return;

        var newBikes = new Dictionary<string, Bike>();
        var newTrails = new Dictionary<string, Trail>();

        foreach(var (playerId, bike) in Arena.Bikes)
        {
            if (!bike.isAlive)
            {
                newBikes[playerId] = bike;
                newTrails[playerId] = Arena.Trails[playerId];
                continue;
            }

            var (newX, newY) = Move(bike);
            bool crashed = IsOutOfBounds(newX, newY) || HitsTrail(newX, newY);

            newBikes[playerId] = bike with {X = newX, Y = newY, isAlive = !crashed};

            var trail = Arena.Trails[playerId];
            trail.Cells.Add((bike.X, bike.Y));
            newTrails[playerId] = trail;
        }

        Arena = Arena with {Bikes = newBikes, Trails = newTrails};

        int alivePlayers = newBikes.Values.Count(b => b.isAlive);
        if (alivePlayers <= 1) isFinished = true;
    }

    private (int x, int y) Move(Bike bike) => bike.Direction switch
    {
        Direction.Up    => (bike.X, bike.Y - 1),
        Direction.Down  => (bike.X, bike.Y + 1),
        Direction.Left  => (bike.X - 1, bike.Y),
        Direction.Right => (bike.X + 1, bike.Y),
        _               => (bike.X, bike.Y)
    };

    private bool IsOutOfBounds(int x, int y) =>
        x < 0 || y < 0 || x >= Arena.Width || y >= Arena.Height;

    private bool HitsTrail(int x, int y) =>
        Arena.Trails.Values.Any(t => t.Cells.Contains((x,y)));

};