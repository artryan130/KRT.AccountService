using KRT.AccountService.Domain.Entities;
using KRT.AccountService.Domain.Enums;
using KRT.AccountService.Domain.ValueObjects;
using KRT.AccountService.Application.Interfaces;
using KRT.AccountService.Domain.Events;

namespace KRT.AccountService.Application.UseCases;

public class CreateAccountCommand
{
    public string Name { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
}

public class CreateAccountHandler
{
    private readonly IAccountRepository _repository;
    private readonly IEventBus _eventBus;

    public CreateAccountHandler(IAccountRepository repository, IEventBus eventBus)
    {
        _repository = repository;
        _eventBus = eventBus;
    }

    public async Task<Guid> HandleAsync(CreateAccountCommand command)
    {
        var account = new KRT.AccountService.Domain.Entities.Account(Guid.NewGuid(), command.Name, new Cpf(command.Cpf), AccountStatus.Active);
        await _repository.AddAsync(account);
        await _eventBus.PublishAsync(new AccountCreatedEvent(account));
        return account.Id;
    }
}
