using Hangfire;
using Hangfire.PostgreSql;
using Ecommerce.Api.Middleware;
using Serilog;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Ecommerce.Api.Utilities;
using Ecommerce.Api.Infrastructure.Data;

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(new ConfigurationBuilder()
        .AddJsonFile("appsettings.json")
        .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production"}.json", true)
        .Build())
    .CreateLogger();

Log.Information("Starting Ecommerce API application");

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Add Serilog
builder.Host.UseSerilog();

// Add services to the container.
builder.Services.AddHttpContextAccessor(); // Required for accessing HttpContext in services

// Add PostgreSQL DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

string hangfireConnectionString = builder.Configuration.GetConnectionString("HangfireConnection")
    ?? builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Hangfire connection string is not configured.");

builder.Services.AddHangfire(config =>
{
    config
        .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
        .UseSimpleAssemblyNameTypeSerializer()
        .UseRecommendedSerializerSettings()
        .UsePostgreSqlStorage(options =>
        {
            options.UseNpgsqlConnection(hangfireConnectionString);
        });
});

builder.Services.AddHangfireServer();

// Register RedisCacheProvider for ICacheProvider
builder.Services.AddSingleton<Ecommerce.Api.Infrastructure.Data.Cache.ICacheProvider>(sp =>
{
    IConfiguration config = sp.GetRequiredService<IConfiguration>();
    string? redisConn = config.GetConnectionString("Redis");
    if (string.IsNullOrWhiteSpace(redisConn))
        throw new InvalidOperationException("Redis connection string is not configured.");
    return new Ecommerce.Api.Infrastructure.Data.Cache.RedisCacheProvider(redisConn);
});

// Register repositories and services here
// Example:
// builder.Services.AddScoped<IProductRepository, ProductRepository>();
// builder.Services.AddScoped<IOrderRepository, OrderRepository>();
// builder.Services.AddScoped<IProductService, ProductService>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddAuthorization();
builder.Services.AddControllers(options =>
{
    options.ModelBinderProviders.Insert(0, new EnumModelBinderProvider());
});
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Ecommerce API", Version = "v1" });
    c.SchemaFilter<EnumSchemaFilter>();
});

WebApplication app = builder.Build();

// Ensure pending EF Core migrations are applied when the container starts
// using (IServiceScope scope = app.Services.CreateScope())
// {
//     AppDbContext dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
//     dbContext.Database.Migrate();
// }

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Ecommerce API v1"));
}

// Add global exception handler middleware (must be early in the pipeline)
app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

// Add custom request logging middleware
app.UseMiddleware<RequestLoggingMiddleware>();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.UseHangfireDashboard("/hangfire");

app.Run();
