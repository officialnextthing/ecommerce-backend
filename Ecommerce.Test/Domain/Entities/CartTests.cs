using Ecommerce.Api.Domain.Entities;

namespace Ecommerce.Test.Domain.Entities;

public class CartTests
{
    [Fact]
    public void Cart_NewInstance_HasEmptyItems()
    {
        // Arrange & Act
        Cart cart = new Cart();

        // Assert
        Assert.Empty(cart.CartItems);
        Assert.Equal(0, cart.Total);
        Assert.Equal(0, cart.ItemCount);
    }

    [Fact]
    public void Cart_WithItems_CalculatesTotalCorrectly()
    {
        // Arrange
        Cart cart = new Cart
        {
            Id = Guid.NewGuid(),
            UserId = Guid.NewGuid()
        };

        List<CartItem> items = new List<CartItem>
        {
            new CartItem { UnitPrice = 10.00m, Quantity = 2 },
            new CartItem { UnitPrice = 25.00m, Quantity = 1 },
            new CartItem { UnitPrice = 5.00m, Quantity = 3 }
        };

        cart.CartItems = items;

        // Act
        decimal total = cart.Total;
        int itemCount = cart.ItemCount;

        // Assert
        Assert.Equal(60.00m, total); // (10*2) + (25*1) + (5*3) = 60
        Assert.Equal(6, itemCount); // 2 + 1 + 3 = 6
    }
}
