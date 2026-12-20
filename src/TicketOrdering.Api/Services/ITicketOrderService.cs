using TicketOrdering.Api.Models;

namespace TicketOrdering.Api.Services;

public interface ITicketOrderService
{
    TicketOrder Create(CreateTicketOrderRequest request);

    IReadOnlyCollection<TicketOrder> GetAll();

    TicketOrder? GetById(Guid id);
}
