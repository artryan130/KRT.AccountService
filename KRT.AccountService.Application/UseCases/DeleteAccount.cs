using KRT.AccountService.Application.Interfaces;
using KRT.AccountService.Domain.Events;

namespace KRT.AccountService.Application.UseCases;

public class DeleteAccountCommand
{
    public Guid Id { get; set; }
}

public class DeleteAccountHandler
{
    private readonly IAccountRepository _repository;
    private readonly IEventBus _eventBus;

    public DeleteAccountHandler(IAccountRepository repository, IEventBus eventBus)
    {
        _repository = repository;
        _eventBus = eventBus;
    }

    public async Task HandleAsync(DeleteAccountCommand command)
    {
        await _repository.DeleteAsync(command.Id);
        await _eventBus.PublishAsync(new AccountDeletedEvent(command.Id));
    }
}
