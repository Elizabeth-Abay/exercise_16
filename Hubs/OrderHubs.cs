using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

[Authorize]
public class OrderHub : Hub
{
    private readonly IOrderAuthorizationService _orderAuth; // or IOrderRepository / DbContext

    public OrderHub(IOrderAuthorizationService orderAuth)
    {
        _orderAuth = orderAuth;
    }

    public async Task Watch(int orderId)
    {
        var userId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier)
                     ?? Context.User?.FindFirstValue("sub");

        var isStaff = Context.User?.IsInRole("Admin") == true
                      || Context.User?.IsInRole("RestaurantStaff") == true;

        if (string.IsNullOrEmpty(userId))
        {
            throw new HubException("Unauthorized user.");
        }

        var canAccessOrder = isStaff || await _orderAuth.UserOwnsOrderAsync(orderId, userId, Context.ConnectionAborted);

        if (!canAccessOrder)
        {
            throw new HubException("You are not authorized to watch this order.");
        }

        await Groups.AddToGroupAsync(Context.ConnectionId, OrderHubGroups.ForOrder(orderId));
    }
}