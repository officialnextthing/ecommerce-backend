namespace Ecommerce.Api.Core.Services;

/// <summary>
/// Interface for product-related business operations
/// </summary>
public interface IProductService
{
    // Define product service methods here
    // Task<Product> GetProductByIdAsync(Guid id);
    // Task<IEnumerable<Product>> GetProductsAsync(ProductFilter filter);
    // Task<Product> CreateProductAsync(CreateProductDto dto);
    // Task<Product> UpdateProductAsync(Guid id, UpdateProductDto dto);
    // Task DeleteProductAsync(Guid id);
}

/// <summary>
/// Interface for order-related business operations
/// </summary>
public interface IOrderService
{
    // Define order service methods here
    // Task<Order> CreateOrderAsync(Guid userId, CreateOrderDto dto);
    // Task<Order> GetOrderByIdAsync(Guid id);
    // Task<IEnumerable<Order>> GetUserOrdersAsync(Guid userId);
    // Task UpdateOrderStatusAsync(Guid orderId, OrderStatus status);
    // Task CancelOrderAsync(Guid orderId);
}

/// <summary>
/// Interface for cart-related business operations
/// </summary>
public interface ICartService
{
    // Define cart service methods here
    // Task<Cart> GetUserCartAsync(Guid userId);
    // Task<Cart> AddToCartAsync(Guid userId, Guid productId, int quantity);
    // Task<Cart> UpdateCartItemAsync(Guid userId, Guid cartItemId, int quantity);
    // Task RemoveFromCartAsync(Guid userId, Guid cartItemId);
    // Task ClearCartAsync(Guid userId);
}
