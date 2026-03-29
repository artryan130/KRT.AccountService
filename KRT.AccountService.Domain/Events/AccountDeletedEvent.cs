namespace KRT.AccountService.Domain.Events;

/// <summary>
/// Event published when an account is deleted.
/// This is a contract between services - should be version-aware.
/// </summary>
public sealed class AccountDeletedEvent : DomainEvent
{
    public Guid AccountId { get; }
    public DateTime DeletedAt { get; }

    /// <summary>
    /// Event schema version for handling multiple versions.
    /// </summary>
    public int SchemaVersion => 1;

    public AccountDeletedEvent(Guid accountId, DateTime deletedAt)
    {
        AccountId = accountId;
        DeletedAt = deletedAt;
    }
}
