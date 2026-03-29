using KRT.AccountService.Domain.Enums;
using KRT.AccountService.Domain.ValueObjects;

namespace KRT.AccountService.Domain.Entities;

/// <summary>
/// Aggregate root representing a bank account.
/// Encapsulates business rules and invariants.
/// </summary>
public class Account
{
    /// <summary>
    /// Unique identifier for the account.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Account holder's full name.
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Account holder's CPF (Brazilian tax ID).
    /// </summary>
    public Cpf Cpf { get; private set; }

    /// <summary>
    /// Current status of the account.
    /// </summary>
    public AccountStatus Status { get; private set; }

    /// <summary>
    /// Timestamp when account was created.
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Timestamp when account was last updated.
    /// </summary>
    public DateTime UpdatedAt { get; private set; }

    // EF Core requires parameterless constructor
    private Account() { }

    /// <summary>
    /// Creates a new account with validation of all invariants.
    /// </summary>
    /// <exception cref="ArgumentException">When invariants are violated.</exception>
    public Account(Guid id, string name, Cpf cpf, AccountStatus status)
    {
        // Invariant: ID must be generated
        Id = id == Guid.Empty ? Guid.NewGuid() : id;

        // Invariant: Name is required and cannot be empty
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Account name is required.", nameof(name));

        // Invariant: CPF is required
        Cpf = cpf ?? throw new ArgumentNullException(nameof(cpf), "CPF is required.");

        // Invariant: Status must be valid
        if (!Enum.IsDefined(typeof(AccountStatus), status))
            throw new ArgumentException("Invalid account status.", nameof(status));

        Name = name;
        Status = status;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Activates the account.
    /// </summary>
    public void Activate()
    {
        if (Status == AccountStatus.Active)
            return;

        Status = AccountStatus.Active;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Deactivates the account.
    /// </summary>
    public void Inactivate()
    {
        if (Status == AccountStatus.Inactive)
            return;

        Status = AccountStatus.Inactive;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Updates account information with validation of invariants.
    /// </summary>
    /// <exception cref="ArgumentException">When invariants are violated.</exception>
    public void Update(string name, Cpf cpf)
    {
        // Invariant: Name is required and cannot be empty
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Account name is required.", nameof(name));

        // Invariant: CPF is required
        if (cpf == null)
            throw new ArgumentNullException(nameof(cpf), "CPF is required.");

        Name = name;
        Cpf = cpf;
        UpdatedAt = DateTime.UtcNow;
    }
}
