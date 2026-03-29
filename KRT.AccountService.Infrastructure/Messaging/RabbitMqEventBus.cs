using KRT.AccountService.Application.Interfaces;
using KRT.AccountService.Domain.Events;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace KRT.AccountService.Infrastructure.Messaging;

/// <summary>
/// Implementation of IEventBus using RabbitMQ.
/// Publishes domain events to be consumed by other microservices.
/// Ensures durability and reliability of event delivery.
/// </summary>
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

        InitializeRabbitMq();
    }

    /// <summary>
    /// Initializes RabbitMQ infrastructure (exchange, queue, binding).
    /// </summary>
    private void InitializeRabbitMq()
    {
        try
        {
            // Declare fanout exchange for publishing events to multiple consumers
            _channel.ExchangeDeclare(
                exchange: ExchangeName,
                type: ExchangeType.Fanout,
                durable: true,
                autoDelete: false,
                arguments: null
            );

            _logger.LogInformation("Exchange declared: {ExchangeName}", ExchangeName);

            // Declare durable queue for reliability
            _channel.QueueDeclare(
                queue: QueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null
            );

            _logger.LogInformation("Queue declared: {QueueName}", QueueName);

            // Bind queue to exchange
            _channel.QueueBind(
                queue: QueueName,
                exchange: ExchangeName,
                routingKey: string.Empty
            );

            _logger.LogInformation("Queue bound to exchange: {QueueName} -> {ExchangeName}", QueueName, ExchangeName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error initializing RabbitMQ infrastructure");
            throw;
        }
    }

    /// <summary>
    /// Publishes a domain event to RabbitMQ.
    /// Events are serialized to JSON and marked as persistent.
    /// </summary>
    /// <typeparam name="TEvent">Type of event being published.</typeparam>
    /// <param name="event">Event to publish.</param>
    /// <exception cref="InvalidOperationException">When publication fails.</exception>
    public Task PublishAsync<TEvent>(TEvent @event) where TEvent : DomainEvent
    {
        try
        {
            // Serialize event to JSON
            var message = JsonSerializer.Serialize(@event, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            var body = Encoding.UTF8.GetBytes(message);

            // Create message properties for durability
            var properties = _channel.CreateBasicProperties();
            properties.Persistent = true;
            properties.ContentType = "application/json";
            properties.ContentEncoding = "utf-8";

            // Add custom headers for tracing
            properties.Headers ??= new Dictionary<string, object>();
            properties.Headers["EventType"] = @event.GetType().Name;
            properties.Headers["EventId"] = @event.EventId.ToString();
            properties.Headers["OccurredOn"] = @event.OccurredOn.ToString("O");

            // Publish event
            _channel.BasicPublish(
                exchange: ExchangeName,
                routingKey: string.Empty,
                basicProperties: properties,
                body: body
            );

            _logger.LogInformation(
                "Event published successfully: EventType={EventType}, EventId={EventId}, MessageSize={MessageSize}",
                @event.GetType().Name,
                @event.EventId,
                body.Length);

            return Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error publishing event: EventType={EventType}, EventId={EventId}",
                @event.GetType().Name,
                @event.EventId);

            throw new InvalidOperationException(
                $"Failed to publish event {typeof(TEvent).Name} with ID {(@event as dynamic)?.EventId}", ex);
        }
    }
}
