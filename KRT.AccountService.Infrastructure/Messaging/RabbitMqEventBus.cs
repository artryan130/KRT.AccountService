using KRT.AccountService.Application.Interfaces;
using KRT.AccountService.Domain.Events;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace KRT.AccountService.Infrastructure.Messaging;

public class RabbitMqEventBus : IEventBus
{
    private readonly IConnection _connection;
    private readonly IModel _channel;
    private readonly ILogger<RabbitMqEventBus> _logger;
    private const string ExchangeName = "account.events";
    private const string QueueName = "account.queue";

    public RabbitMqEventBus(IConnection connection, ILogger<RabbitMqEventBus> logger)
    {
        _connection = connection;
        _channel = _connection.CreateModel();
        _logger = logger;

        // Exchange
        _channel.ExchangeDeclare(
            exchange: ExchangeName,
            type: ExchangeType.Fanout,
            durable: true
        );

        // Queue
        _channel.QueueDeclare(
            queue: QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null
        );

        // Binding
        _channel.QueueBind(
            queue: QueueName,
            exchange: ExchangeName,
            routingKey: ""
        );
    }

    public Task PublishAsync<TEvent>(TEvent @event) where TEvent : DomainEvent
    {
        var message = JsonSerializer.Serialize(@event, @event.GetType());
        var body = Encoding.UTF8.GetBytes(message);

        var properties = _channel.CreateBasicProperties();
        properties.Persistent = true;

        _channel.BasicPublish(
            exchange: ExchangeName,
            routingKey: "",
            basicProperties: properties,
            body: body
        );

        _logger.LogInformation("Event published: {EventType}", @event.GetType().Name);

        return Task.CompletedTask;
    }
}