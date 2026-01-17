namespace Ecommerce.Api.DTOs;

public abstract class BaseDTO<T>
{
    public abstract void Validate();
    public abstract T ToEntity(dynamic? context = null);
    public abstract void Normalize();
}
