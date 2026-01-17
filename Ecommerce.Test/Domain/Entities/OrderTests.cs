using Ecommerce.Api.Domain.Entities;

namespace Ecommerce.Test.Domain.Entities;

public class OrderTests
{
    [Fact]
    public void Order_NewInstance_HasDefaultValues()
    {
        // Arrange & Act
        Order order = new Order();

        // Assert
        Assert.Equal(Guid.Empty, order.Id);
        Assert.Equal(string.Empty, order.OrderNumber);
        Assert.Equal(OrderStatus.Pending, order.Status);
        Assert.Equal(PaymentStatus.Pending, order.PaymentStatus);
        Assert.Equal(0, order.SubTotal);
        Assert.Equal(0, order.Tax);
        Assert.Equal(0, order.ShippingCost);
        Assert.Null(order.DiscountAmount);
        Assert.Equal(0, order.Total);
        Assert.Empty(order.OrderItems);
    }

    [Fact]
    public void Order_SetProperties_ReturnsCorrectValues()
    {
        // Arrange
        Guid id = Guid.NewGuid();
        Guid userId = Guid.NewGuid();
        string orderNumber = "ORD-2026-001";
        decimal subTotal = 100.00m;
        decimal tax = 10.00m;
        decimal shippingCost = 5.00m;
        decimal total = 115.00m;

        // Act
        Order order = new Order
        {
            Id = id,
            UserId = userId,
            OrderNumber = orderNumber,
            Status = OrderStatus.Confirmed,
            SubTotal = subTotal,
            Tax = tax,
            ShippingCost = shippingCost,
            Total = total,
            PaymentStatus = PaymentStatus.Completed
        };

        // Assert
        Assert.Equal(id, order.Id);
        Assert.Equal(userId, order.UserId);
        Assert.Equal(orderNumber, order.OrderNumber);
        Assert.Equal(OrderStatus.Confirmed, order.Status);
        Assert.Equal(subTotal, order.SubTotal);
        Assert.Equal(tax, order.Tax);
        Assert.Equal(shippingCost, order.ShippingCost);
        Assert.Equal(total, order.Total);
        Assert.Equal(PaymentStatus.Completed, order.PaymentStatus);
    }

    [Theory]
    [InlineData(OrderStatus.Pending)]
    [InlineData(OrderStatus.Confirmed)]
    [InlineData(OrderStatus.Processing)]
    [InlineData(OrderStatus.Shipped)]
    [InlineData(OrderStatus.Delivered)]
    [InlineData(OrderStatus.Cancelled)]
    [InlineData(OrderStatus.Refunded)]
    public void Order_AllStatusValues_AreValid(OrderStatus status)
    {
        // Arrange
        Order order = new Order();

        // Act
        order.Status = status;

        // Assert
        Assert.Equal(status, order.Status);
    }
}
