namespace TicketOrdering.Api.Models;

public sealed record TicketOrder(
    Guid Id,
    string CustomerName,
    string TicketType,
    int Quantity,
    decimal UnitPrice,
    decimal TotalPrice,
    DateTimeOffset CreatedAtUtc);
