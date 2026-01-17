using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Ecommerce.Api.Utilities;

/// <summary>
/// Model binder provider for enum types
/// </summary>
public class EnumModelBinderProvider : IModelBinderProvider
{
    public IModelBinder? GetBinder(ModelBinderProviderContext context)
    {
        if (context == null)
        {
            throw new ArgumentNullException(nameof(context));
        }

        Type modelType = context.Metadata.UnderlyingOrModelType;

        if (modelType.IsEnum)
        {
            Type binderType = typeof(EnumModelBinder<>).MakeGenericType(modelType);
            return (IModelBinder?)Activator.CreateInstance(binderType);
        }

        return null;
    }
}
