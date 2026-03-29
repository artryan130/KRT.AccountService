using KRT.AccountService.Domain.Events;
using System.Threading.Tasks;

namespace KRT.AccountService.Application.Interfaces;

public interface IEventBus
{
    Task PublishAsync<TEvent>(TEvent @event) where TEvent : DomainEvent;
}
