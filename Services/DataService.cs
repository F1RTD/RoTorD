using Microsoft.AspNetCore.SignalR;
using RoTorD.Hubs;

namespace RoTorD.Services
{
    public class DataService
    {
        private readonly IHubContext<DataHub> _hub;

        public DataService(IHubContext<DataHub> hub)
        {
            _hub = hub;
        }

        public async Task PushUpdate(string message)
        {
            await _hub.Clients.All.SendAsync("ReceiveData", message);
        }
    }
}
