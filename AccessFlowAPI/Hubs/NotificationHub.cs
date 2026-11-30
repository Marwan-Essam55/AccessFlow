using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace AccessFlowAPI.Hubs
{
    [Authorize]
    public class NotificationHub : Hub
    {
        public override async Task OnConnectedAsync()
        {
            if (Context.User?.IsInRole("IT") == true)
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, "IT");
            }

            await base.OnConnectedAsync();
        }
    }
}