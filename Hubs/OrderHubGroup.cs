public static class OrderHubGroups
{
    public static string ForOrder(int orderId) => $"order-{orderId}";
}


public async Task Watch(int orderId)
{
    await Groups.AddToGroupAsync(Context.ConnectionId, OrderHubGroups.ForOrder(orderId));
}

public async Task Unwatch(int orderId)
{
    await Groups.RemoveFromGroupAsync(Context.ConnectionId, OrderHubGroups.ForOrder(orderId));
}


const watchedOrderIds = new Set<number>();

async function watchOrder(connection: signalR.HubConnection, orderId: number) {
  watchedOrderIds.add(orderId);
  if (connection.state === signalR.HubConnectionState.Connected) {
    await connection.invoke("Watch", orderId);
  }
}

connection.onreconnected(async () => {
  for (const orderId of watchedOrderIds) {
    await connection.invoke("Watch", orderId);
  }
});