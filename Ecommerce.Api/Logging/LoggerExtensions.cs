using Serilog.Context;

namespace Ecommerce.Api.Logging;

/// <summary>
/// Extension methods for structured logging with contextual enrichment
/// </summary>
public static class LoggerExtensions
{
    /// <summary>
    /// Log with additional structured properties
    /// </summary>
    public static void LogWithContext(
        this ILogger logger,
        LogLevel logLevel,
        string messageTemplate,
        Dictionary<string, object> properties,
        params object[] args)
    {
        using (EnrichWithProperties(properties))
        {
            logger.Log(logLevel, messageTemplate, args);
        }
    }

    /// <summary>
    /// Log information with structured properties
    /// </summary>
    public static void LogInformationWithContext(
        this ILogger logger,
        string messageTemplate,
        Dictionary<string, object> properties,
        params object[] args)
    {
        using (EnrichWithProperties(properties))
        {
            logger.LogInformation(messageTemplate, args);
        }
    }

    /// <summary>
    /// Log warning with structured properties
    /// </summary>
    public static void LogWarningWithContext(
        this ILogger logger,
        string messageTemplate,
        Dictionary<string, object> properties,
        params object[] args)
    {
        using (EnrichWithProperties(properties))
        {
            logger.LogWarning(messageTemplate, args);
        }
    }

    /// <summary>
    /// Log error with structured properties
    /// </summary>
    public static void LogErrorWithContext(
        this ILogger logger,
        Exception exception,
        string messageTemplate,
        Dictionary<string, object> properties,
        params object[] args)
    {
        using (EnrichWithProperties(properties))
        {
            logger.LogError(exception, messageTemplate, args);
        }
    }

    /// <summary>
    /// Create a disposable scope that enriches logs with properties
    /// </summary>
    private static IDisposable EnrichWithProperties(Dictionary<string, object> properties)
    {
        List<IDisposable> disposables = new List<IDisposable>();

        foreach (KeyValuePair<string, object> property in properties)
        {
            disposables.Add(LogContext.PushProperty(property.Key, property.Value));
        }

        return new CompositeDisposable(disposables);
    }

    private class CompositeDisposable : IDisposable
    {
        private readonly List<IDisposable> _disposables;

        public CompositeDisposable(List<IDisposable> disposables)
        {
            _disposables = disposables;
        }

        public void Dispose()
        {
            foreach (IDisposable disposable in _disposables)
            {
                disposable.Dispose();
            }
        }
    }
}
