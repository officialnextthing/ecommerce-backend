namespace Ecommerce.Api.Logging;

/// <summary>
/// Log event IDs for consistent event tracking across the application
/// </summary>
public static class LogEvents
{
    // Request/Response Events (1000-1999)
    public const int RequestStarted = 1000;
    public const int RequestCompleted = 1001;
    public const int RequestFailed = 1002;

    // Business Logic Events (2000-2999)
    public const int DataRetrieved = 2000;
    public const int DataCreated = 2001;
    public const int DataUpdated = 2002;
    public const int DataDeleted = 2003;
    public const int BusinessValidationFailed = 2010;
    public const int BusinessRuleViolation = 2011;

    // Ecommerce Specific Events (2100-2199)
    public const int OrderCreated = 2100;
    public const int OrderUpdated = 2101;
    public const int OrderCancelled = 2102;
    public const int OrderShipped = 2103;
    public const int OrderDelivered = 2104;
    public const int ProductAddedToCart = 2110;
    public const int ProductRemovedFromCart = 2111;
    public const int CartCleared = 2112;
    public const int PaymentProcessed = 2120;
    public const int PaymentFailed = 2121;
    public const int RefundProcessed = 2122;

    // External Service Events (3000-3999)
    public const int ExternalApiCallStarted = 3000;
    public const int ExternalApiCallCompleted = 3001;
    public const int ExternalApiCallFailed = 3002;
    public const int PaymentGatewayCallStarted = 3010;
    public const int PaymentGatewayCallCompleted = 3011;
    public const int PaymentGatewayCallFailed = 3012;

    // Security Events (4000-4999)
    public const int AuthenticationSuccess = 4000;
    public const int AuthenticationFailed = 4001;
    public const int AuthorizationFailed = 4002;
    public const int UnauthorizedAccess = 4003;
    public const int PasswordChanged = 4010;
    public const int AccountLocked = 4011;
    public const int AccountUnlocked = 4012;

    // System Events (5000-5999)
    public const int SystemStartup = 5000;
    public const int SystemShutdown = 5001;
    public const int ConfigurationLoaded = 5002;
    public const int DatabaseConnectionFailed = 5010;
    public const int CacheConnectionFailed = 5011;
    public const int BackgroundJobStarted = 5020;
    public const int BackgroundJobCompleted = 5021;
    public const int BackgroundJobFailed = 5022;
}
