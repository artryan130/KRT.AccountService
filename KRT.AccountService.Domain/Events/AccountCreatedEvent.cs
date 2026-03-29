using KRT.AccountService.Domain.Entities;

namespace KRT.AccountService.Domain.Events;

public class AccountCreatedEvent : DomainEvent
{
    public KRT.AccountService.Domain.Entities.Account Entity { get; }
    public AccountCreatedEvent(KRT.AccountService.Domain.Entities.Account entity)
    {
        Entity = entity;
    }
}
