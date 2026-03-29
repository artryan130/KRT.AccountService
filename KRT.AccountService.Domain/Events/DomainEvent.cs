namespace KRT.AccountService.Domain.Events;

/// <summary>
/// Base class for all domain events. Represents contracts between microservices.
/// </summary>
public abstract class DomainEvent
{
    /// <summary>
    /// UTC timestamp when the event occurred.
    /// </summary>
    public DateTime OccurredOn { get; } = DateTime.UtcNow;

    /// <summary>
    /// Event identifier for tracing and idempotency.
    /// </summary>
    public Guid EventId { get; } = Guid.NewGuid();
}
