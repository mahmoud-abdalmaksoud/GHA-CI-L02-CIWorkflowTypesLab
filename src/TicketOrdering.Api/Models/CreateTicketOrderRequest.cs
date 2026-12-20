namespace TicketOrdering.Api.Models;

public sealed record CreateTicketOrderRequest(
    string CustomerName,
    string TicketType,
    int Quantity,
    decimal UnitPrice);
