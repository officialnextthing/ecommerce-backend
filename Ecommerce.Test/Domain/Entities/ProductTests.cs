using Ecommerce.Api.Domain.Entities;

namespace Ecommerce.Test.Domain.Entities;

public class ProductTests
{
    [Fact]
    public void Product_NewInstance_HasDefaultValues()
    {
        // Arrange & Act
        Product product = new Product();

        // Assert
        Assert.Equal(Guid.Empty, product.Id);
        Assert.Equal(string.Empty, product.Name);
        Assert.Equal(string.Empty, product.Description);
        Assert.Equal(string.Empty, product.Sku);
        Assert.Equal(0, product.Price);
        Assert.Null(product.DiscountPrice);
        Assert.Equal(0, product.StockQuantity);
        Assert.Null(product.ImageUrl);
        Assert.True(product.IsActive);
    }

    [Fact]
    public void Product_SetProperties_ReturnsCorrectValues()
    {
        // Arrange
        Guid id = Guid.NewGuid();
        string name = "Test Product";
        string description = "Test Description";
        string sku = "TEST-SKU-001";
        decimal price = 99.99m;
        decimal discountPrice = 79.99m;
        int stockQuantity = 100;
        string imageUrl = "https://example.com/image.jpg";

        // Act
        Product product = new Product
        {
            Id = id,
            Name = name,
            Description = description,
            Sku = sku,
            Price = price,
            DiscountPrice = discountPrice,
            StockQuantity = stockQuantity,
            ImageUrl = imageUrl,
            IsActive = true
        };

        // Assert
        Assert.Equal(id, product.Id);
        Assert.Equal(name, product.Name);
        Assert.Equal(description, product.Description);
        Assert.Equal(sku, product.Sku);
        Assert.Equal(price, product.Price);
        Assert.Equal(discountPrice, product.DiscountPrice);
        Assert.Equal(stockQuantity, product.StockQuantity);
        Assert.Equal(imageUrl, product.ImageUrl);
        Assert.True(product.IsActive);
    }
}
