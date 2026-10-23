using Microsoft.AspNetCore.SignalR;

namespace VMFRAM.Api.Hubs;

public class DashboardHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, "DashboardClients");
        await base.OnConnectedAsync();
    }

    public async Task JoinDashboardGroup()
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, "DashboardClients");
    }

    public async Task LeaveDashboardGroup()
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, "DashboardClients");
    }
}
