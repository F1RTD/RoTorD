using Microsoft.AspNetCore.SignalR;

namespace RoTorD.Hubs
{
    public class DataHub : Hub
    {
        public async Task SendData(string message)
        {
            await Clients.All.SendAsync("ReceiveData", message);
        }
    }
}
