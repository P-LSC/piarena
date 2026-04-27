namespace PiArena.Server.Game.Config;

/// <summary>Strongly-typed game configuration loaded from gamesettings.json.</summary>
public class GameSettings
{
    public int TickRateMs{get; init;}
    public int MaxPlayersPerMatch{get; init;}
    public int LobbyCountdownSeconds{get; init;}
    public int ResultScreenSeconds{get; init;}
    public Dictionary<string, GridSize> GridSizes{get; init;} = [];
}

public record GridSize(int Width, int Height);

