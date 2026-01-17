namespace Ecommerce.Api.Core.Behaviours;


public interface IBehaviour
{
}


public interface IBehaviour<TRequest, TResponse> : IBehaviour
{
    Task<TResponse> HandleAsync(TRequest request);
}
