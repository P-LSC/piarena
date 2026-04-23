using Microsoft.AspNetCore.SignalR;                                                                                                               
        
namespace PiArena.Server.Hubs;                                                                                                                    

/// <summary>Hub managing real-time game connections.</summary>                                                                                   
public class GameHub : Hub
{
    public override async Task OnConnectedAsync()                                                                                                 
    {
        await base.OnConnectedAsync();                                                                                                            
    }    

    public override async Task OnDisconnectedAsync(Exception? exception)                                                                          
    {
        await base.OnDisconnectedAsync(exception);                                                                                                
    }    
}
