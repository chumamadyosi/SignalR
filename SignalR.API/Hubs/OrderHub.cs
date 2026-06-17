using Microsoft.AspNetCore.SignalR;

namespace SignalR.API.Hubs
{
    public class OrderHub : Hub
    {
        //public async Task SendOrderStatusUpdate(Order order)
        //{
        //    await Clients.All.SendAsync("OrderStatusUpdate", order);
        //}
    }

    public class Order
    {
        public long OrderId { get; set; }
        public Status Status { get; set; }
    }

    public enum Status
    {
        Inprogress,
        Completed,
        Cancelled
    }
}
