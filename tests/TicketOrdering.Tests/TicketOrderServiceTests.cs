using TicketOrdering.Api.Models;
using TicketOrdering.Api.Services;
using Xunit;

namespace TicketOrdering.Tests;

public sealed class TicketOrderServiceTests
{
    [Fact]
    public void Create_ValidRequest_CalculatesTotalPrice()
    {
        var service = new TicketOrderService();
        var request = new CreateTicketOrderRequest("Alex", "Standard", 2, 50m);

        var order = service.Create(request);

        Assert.Equal(100m, order.TotalPrice);
        Assert.Equal("Alex", order.CustomerName);
        Assert.Equal(2, order.Quantity);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Create_NonPositiveQuantity_ThrowsArgumentException(int quantity)
    {
        var service = new TicketOrderService();
        var request = new CreateTicketOrderRequest("Alex", "Standard", quantity, 50m);

        Assert.Throws<ArgumentException>(() => service.Create(request));
    }

    [Fact]
    public void Create_NonPositiveUnitPrice_ThrowsArgumentException()
    {
        var service = new TicketOrderService();
        var request = new CreateTicketOrderRequest("Alex", "Standard", 2, 0m);

        Assert.Throws<ArgumentException>(() => service.Create(request));
    }

    [Fact]
    public void Create_BlankCustomerName_ThrowsArgumentException()
    {
        var service = new TicketOrderService();
        var request = new CreateTicketOrderRequest(" ", "Standard", 2, 50m);

        Assert.Throws<ArgumentException>(() => service.Create(request));
    }

    [Fact]
    public void GetById_ExistingOrder_ReturnsTheCreatedOrder()
    {
        var service = new TicketOrderService();
        var created = service.Create(
            new CreateTicketOrderRequest("Alex", "Standard", 1, 50m));

        var retrieved = service.GetById(created.Id);

        Assert.Same(created, retrieved);
    }

    [Fact]
    public void GetById_UnknownIdentifier_ReturnsNull()
    {
        var service = new TicketOrderService();

        var retrieved = service.GetById(Guid.NewGuid());

        Assert.Null(retrieved);
    }
}
