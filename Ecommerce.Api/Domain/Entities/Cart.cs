namespace Ecommerce.Api.Domain.Entities;

/// <summary>
/// Shopping cart entity
/// </summary>
public class Cart : BaseEntity
{
    public Guid UserId { get; set; }
    public DateTime? ExpiresAt { get; set; }
    
    // Navigation properties
    public virtual User? User { get; set; }
    public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    
    public decimal Total => CartItems.Sum(item => item.Total);
    public int ItemCount => CartItems.Sum(item => item.Quantity);
}
