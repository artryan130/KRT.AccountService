using KRT.AccountService.Domain.Entities;
using KRT.AccountService.Domain.Events;

namespace KRT.AccountService.Application.Mappers;

/// <summary>
/// Maps domain entities to integration events.
/// Keeps events decoupled from domain entities.
/// </summary>
public static class EventMapper
{
    /// <summary>
    /// Maps account entity to AccountCreatedEvent.
    /// </summary>
    public static AccountCreatedEvent ToCreatedEvent(Account account)
    {
        return new AccountCreatedEvent(
            account.Id,
            account.Name,
            account.Cpf.Value,
            account.Status.ToString()
        );
    }

    /// <summary>
    /// Maps account entity to AccountUpdatedEvent.
    /// </summary>
    public static AccountUpdatedEvent ToUpdatedEvent(Account account)
    {
        return new AccountUpdatedEvent(
            account.Id,
            account.Name,
            account.Cpf.Value,
            account.Status.ToString()
        );
    }

    /// <summary>
    /// Creates an AccountDeletedEvent for the given account ID.
    /// </summary>
    public static AccountDeletedEvent ToDeletedEvent(Guid accountId)
    {
        return new AccountDeletedEvent(
            accountId,
            DateTime.UtcNow
        );
    }
}
