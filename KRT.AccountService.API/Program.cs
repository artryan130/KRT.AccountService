using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
using KRT.AccountService.Infrastructure.Persistence;
using KRT.AccountService.Infrastructure.Persistence.Repositories;
using KRT.AccountService.Infrastructure.Cache;
using KRT.AccountService.Infrastructure.Messaging;
using KRT.AccountService.Infrastructure.Messaging.Consumers;
using KRT.AccountService.Application.UseCases;
using KRT.AccountService.Application.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database
builder.Services.AddDbContext<AccountDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Redis cache (StackExchange)
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration["Redis:Configuration"];
});

// RabbitMQ connection
builder.Services.AddSingleton<IConnection>(sp =>
{
    var cfg = builder.Configuration;
    var factory = new ConnectionFactory()
    {
        HostName = cfg["RabbitMq:Host"] ?? "rabbitmq",
        UserName = cfg["RabbitMq:User"] ?? "guest",
        Password = cfg["RabbitMq:Password"] ?? "guest"
    };
    if (int.TryParse(cfg["RabbitMq:Port"], out var port)) factory.Port = port;
    return factory.CreateConnection();
});

// Repositories / infra
builder.Services.AddScoped<IAccountRepository, AccountRepository>();
builder.Services.AddScoped<ICacheService, RedisCacheService>();
builder.Services.AddScoped<IEventBus, RabbitMqEventBus>();

// Application handlers
builder.Services.AddScoped<CreateAccountHandler>();
builder.Services.AddScoped<GetAccountByIdHandler>();
builder.Services.AddScoped<GetAllAccountsHandler>();
builder.Services.AddScoped<UpdateAccountHandler>();
builder.Services.AddScoped<DeleteAccountHandler>();

// Background consumers
builder.Services.AddHostedService<FraudServiceConsumer>();
builder.Services.AddHostedService<CardServiceConsumer>();

var app = builder.Build();

// Apply migrations at startup (will create DB if not exists)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AccountDbContext>();
    db.Database.Migrate();
}

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
