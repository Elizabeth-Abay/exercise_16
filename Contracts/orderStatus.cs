namespace AddisEats.Api.Contracts.Orders;

public record OrderStatusDto(
    int OrderId,
    string Status,
    DateTime UpdatedAtUtc
);