using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using SignalR.API;
using SignalR.API.Hubs;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly IHubContext<OrderHub> _hubContext;

    public OrdersController(IHubContext<OrderHub> hubContext)
    {
        _hubContext = hubContext;
    }

    [HttpPut("{orderId:long}/status")]
    public async Task<IActionResult> UpdateOrderStatus(long orderId, [FromBody] UpdateOrderStatusRequest request)
    {
        var order = new Order
        {
            OrderId = orderId,
            Status = request.Status
        };

        await _hubContext.Clients.All.SendAsync("OrderStatusUpdated", order);

        return Ok(order);
    }
}
