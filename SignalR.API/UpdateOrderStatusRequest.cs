using SignalR.API.Hubs;

namespace SignalR.API
{
    public class UpdateOrderStatusRequest
    {
        public Status Status { get; set; }
    }
}
