using PiArena.Server.Game.Config;
using PiArena.Server.Game.Loop;
using PiArena.Server.Hubs;


var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile(
    Path.Combine(builder.Environment.ContentRootPath, "../../config/gamesettings.json"),
    optional: false,
    reloadOnChange: true
);

builder.Services.Configure<GameSettings>(
    builder.Configuration
);

builder.Services.AddSignalR();
builder.Services.AddHostedService<GameLoop>();

var app = builder.Build();
app.MapHub<GameHub>("/gamehub");
app.Run();

