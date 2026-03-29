namespace KRT.AccountService.Domain.Events;

/// <summary>
/// Event published when an account is created.
/// This is a contract between services - should be version-aware.
/// </summary>
public sealed class AccountCreatedEvent : DomainEvent
{
    public Guid AccountId { get; }
    public string Name { get; }
    public string Cpf { get; }
    public string Status { get; }

    /// <summary>
    /// Event schema version for handling multiple versions.
    /// </summary>
    public int SchemaVersion => 1;

    public AccountCreatedEvent(Guid accountId, string name, string cpf, string status)
    {
        AccountId = accountId;
        Name = name;
        Cpf = cpf;
        Status = status;
    }
}
