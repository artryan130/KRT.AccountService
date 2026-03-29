using KRT.AccountService.Domain.Entities;

namespace KRT.AccountService.Domain.Events;

public class AccountDeletedEvent : DomainEvent
{
    public Guid AccountId { get; }
    public AccountDeletedEvent(Guid accountId)
    {
        AccountId = accountId;
    }
}
