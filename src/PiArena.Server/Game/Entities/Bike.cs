namespace PiArena.Server.Game.Entities;

/// <summary>A player's light cycle — position, direction, and alive state.</summary>
public record Bike(
    string PlayerId,
    int X,
    int Y,
    Direction Direction,
    bool isAlive = true
);

