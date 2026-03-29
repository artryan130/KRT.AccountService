using KRT.AccountService.Domain.ValueObjects;
using KRT.AccountService.Application.Interfaces;
using KRT.AccountService.Domain.Events;

namespace KRT.AccountService.Application.UseCases;

public class UpdateAccountCommand
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
}

public class UpdateAccountHandler
{
    private readonly IAccountRepository _repository;
    private readonly IEventBus _eventBus;

    public UpdateAccountHandler(IAccountRepository repository, IEventBus eventBus)
    {
        _repository = repository;
        _eventBus = eventBus;
    }

    public async Task HandleAsync(UpdateAccountCommand command)
    {
        var account = await _repository.GetByIdAsync(command.Id) ?? throw new Exception("Account not found");
        account.Update(command.Name, new Cpf(command.Cpf));
        await _repository.UpdateAsync(account);
        await _eventBus.PublishAsync(new AccountUpdatedEvent(account));
    }
}
