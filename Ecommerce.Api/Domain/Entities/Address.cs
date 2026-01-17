namespace Ecommerce.Api.Domain.Entities;

/// <summary>
/// Address entity for shipping and billing
/// </summary>
public class Address : BaseEntity
{
    public Guid UserId { get; set; }
    public AddressType Type { get; set; } = AddressType.Shipping;
    public bool IsDefault { get; set; }
    public string Street { get; set; } = string.Empty;
    public string? Street2 { get; set; }
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    
    // Navigation properties
    public virtual User? User { get; set; }
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}

public enum AddressType
{
    Shipping,
    Billing,
    Both
}
