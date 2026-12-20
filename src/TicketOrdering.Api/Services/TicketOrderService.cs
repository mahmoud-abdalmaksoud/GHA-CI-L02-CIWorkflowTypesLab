using System.Collections.Concurrent;
using TicketOrdering.Api.Models;

namespace TicketOrdering.Api.Services;

public sealed class TicketOrderService : ITicketOrderService
{
    private readonly ConcurrentDictionary<Guid, TicketOrder> _orders = new();

    public TicketOrder Create(CreateTicketOrderRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.CustomerName))
        {
            throw new ArgumentException("Customer name is required.", nameof(request));
        }

        if (string.IsNullOrWhiteSpace(request.TicketType))
        {
            throw new ArgumentException("Ticket type is required.", nameof(request));
        }

        if (request.Quantity <= 0)
        {
            throw new ArgumentException("Ticket quantity must be greater than zero.", nameof(request));
        }

        if (request.UnitPrice <= 0m)
        {
            throw new ArgumentException("Unit price must be greater than zero.", nameof(request));
        }

        var order = new TicketOrder(
            Guid.NewGuid(),
            request.CustomerName.Trim(),
            request.TicketType.Trim(),
            request.Quantity,
            request.UnitPrice,
            checked(request.Quantity * request.UnitPrice),
            DateTimeOffset.UtcNow);

        if (!_orders.TryAdd(order.Id, order))
        {
            throw new InvalidOperationException("The generated order identifier already exists.");
        }

        return order;
    }

    public IReadOnlyCollection<TicketOrder> GetAll()
    {
        return _orders.Values
                .OrderBy(order => order.CreatedAtUtc)
                .ToArray();
    }

    public TicketOrder? GetById(Guid id)
    {
        return _orders.TryGetValue(id, out var order) ? order : null;
    }
}
