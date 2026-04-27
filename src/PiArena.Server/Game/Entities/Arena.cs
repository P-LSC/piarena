using PiArena.Server.Game.Entities;

namespace PiServer.Server.Game.Entities;

/// <summary>The grid-based playing field for a match.</summary>
public record Arena(
    int Width,
    int Height,
    Dictionary<string, Bike> Bikes,
    Dictionary<string, Trail> Trails
);

