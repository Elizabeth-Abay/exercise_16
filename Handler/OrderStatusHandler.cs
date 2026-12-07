using AddisEats.Api.Contracts.Orders;
using AddisEats.Api.Hubs;
using Microsoft.AspNetCore.SignalR;

public sealed class OrderStatusChangedHandler
{
    private readonly IHubContext<OrderHub> _hubContext;

    public OrderStatusChangedHandler(IHubContext<OrderHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public async Task HandleAsync(int orderId, string newStatus, DateTime updatedAtUtc, CancellationToken ct = default)
    {
        var dto = new OrderStatusDto(orderId, newStatus, updatedAtUtc);

        await _hubContext.Clients
            .Group(OrderHubGroups.ForOrder(orderId))
            .SendAsync("OrderStatusChanged", dto, cancellationToken: ct);
    }
}