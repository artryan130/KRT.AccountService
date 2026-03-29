using KRT.AccountService.Domain.Entities;

namespace KRT.AccountService.Domain.Events;

public class AccountUpdatedEvent : DomainEvent
{
    public KRT.AccountService.Domain.Entities.Account Entity { get; }
    public AccountUpdatedEvent(KRT.AccountService.Domain.Entities.Account entity)
    {
        Entity = entity;
    }
}
