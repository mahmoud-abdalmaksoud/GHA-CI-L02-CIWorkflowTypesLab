using Microsoft.AspNetCore.Mvc;
using TicketOrdering.Api.Models;
using TicketOrdering.Api.Services;

namespace TicketOrdering.Api.Controllers;

[ApiController]
[Route("api/orders")]
public sealed class OrdersController : ControllerBase
{
    private readonly ITicketOrderService _orderService;

    public OrdersController(ITicketOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpPost]
    [ProducesResponseType<TicketOrder>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<TicketOrder> Create(CreateTicketOrderRequest request)
    {
        try
        {
            var order = _orderService.Create(request);
            return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { error = exception.Message });
        }
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyCollection<TicketOrder>>(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyCollection<TicketOrder>> GetAll()
    {
        return Ok(_orderService.GetAll());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<TicketOrder>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<TicketOrder> GetById(Guid id)
    {
        var order = _orderService.GetById(id);

        if (order is null)
        {
            return NotFound();
        }

        return Ok(order);
    }
}
