import * as signalR from "@microsoft/signalr";

export interface OrderStatusDto {
  orderId: number;
  status: string;
  updatedAtUtc: string;
}

export function createOrderHubConnection(
  hubUrl: string,
  getAccessToken: () => string | Promise<string>
): signalR.HubConnection {
  return new signalR.HubConnectionBuilder()
    .withUrl(hubUrl, {
      accessTokenFactory: () => getAccessToken(),
    })
    .withAutomaticReconnect([0, 2000, 5000, 10000, 30000])
    .configureLogging(signalR.LogLevel.Information)
    .build();
}


const connection = createOrderHubConnection(
  "https://localhost:5001/hubs/orders",
  () => localStorage.getItem("accessToken") ?? ""
);

connection.on("OrderStatusChanged", (payload: OrderStatusDto) => {
  console.log("Live order update:", payload);
  // Update UI state directly from `payload.status`
});

await connection.start();
await connection.invoke("Watch", 1042);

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


connection.onreconnected(async () => {
  for (const orderId of watchedOrderIds) {
    await connection.invoke("Watch", orderId);

    const response = await fetch(`/api/orders/${orderId}`, {
      headers: {
        Authorization: `Bearer ${localStorage.getItem("accessToken") ?? ""}`,
      },
    });

    if (response.ok) {
      const latestOrder = await response.json();
      applyOrderSnapshot(latestOrder);
    }
  }
});