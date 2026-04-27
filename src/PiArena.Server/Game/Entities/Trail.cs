namespace PiArena.Server.Game.Entities;

/// <summary>The permanent wall of cells left behind a moving bike.</summary>
public record Trail(string PlayerId, HashSet<(int X, int Y)> Cells);

