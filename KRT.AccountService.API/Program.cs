using KRT.AccountService.Application.Interfaces;
using KRT.AccountService.Application.UseCases;
using KRT.AccountService.Infrastructure.Cache;
using KRT.AccountService.Infrastructure.Messaging;
using KRT.AccountService.Infrastructure.Messaging.Consumers;
using KRT.AccountService.Infrastructure.Persistence;
using KRT.AccountService.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;

var builder = WebApplication.CreateBuilder(args);

// Add logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database - PostgreSQL with EF Core
builder.Services.AddDbContext<AccountDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Distributed Cache - Redis
builder.Services.AddStackExchangeRedisCache(options =>
{
    var redisConfiguration = builder.Configuration["Redis:Configuration"];
    if (string.IsNullOrEmpty(redisConfiguration))
    {
        throw new InvalidOperationException("Redis configuration is not set");
    }
    options.Configuration = redisConfiguration;
});

// RabbitMQ connection for event publishing
builder.Services.AddSingleton<IConnection>(sp =>
{
    var logger = sp.GetRequiredService<ILogger<IConnection>>();
    try
    {
        var cfg = builder.Configuration;
        var factory = new ConnectionFactory()
        {
            HostName = cfg["RabbitMq:Host"] ?? "rabbitmq",
            UserName = cfg["RabbitMq:User"] ?? "guest",
            Password = cfg["RabbitMq:Password"] ?? "guest",
            DispatchConsumersAsync = true,
            AutomaticRecoveryEnabled = true
        };

        if (int.TryParse(cfg["RabbitMq:Port"], out var port))
        {
            factory.Port = port;
        }

        var connection = factory.CreateConnection();
        logger.LogInformation("RabbitMQ connection established successfully");
        return connection;
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Failed to establish RabbitMQ connection");
        throw;
    }
});

// Infrastructure Services
builder.Services.AddScoped<IAccountRepository, AccountRepository>();
builder.Services.AddScoped<ICacheService, RedisCacheService>();
builder.Services.AddScoped<IEventBus, RabbitMqEventBus>();

// Application Handlers (Use Cases)
builder.Services.AddScoped<CreateAccountHandler>();
builder.Services.AddScoped<GetAccountByIdHandler>();
builder.Services.AddScoped<GetAllAccountsHandler>();
builder.Services.AddScoped<UpdateAccountHandler>();
builder.Services.AddScoped<DeleteAccountHandler>();

// Background consumers for event processing
builder.Services.AddHostedService<FraudServiceConsumer>();
builder.Services.AddHostedService<CardServiceConsumer>();

var app = builder.Build();

// Database migration
using (var scope = app.Services.CreateScope())
{
    try
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<AccountDbContext>();
        dbContext.Database.Migrate();
        app.Logger.LogInformation("Database migrations completed successfully");
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Database migration failed");
        throw;
    }
}

// Configure HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
