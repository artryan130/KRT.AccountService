using KRT.AccountService.Application.Interfaces;
using KRT.AccountService.Application.Mappers;
using KRT.AccountService.Domain.Entities;
using KRT.AccountService.Domain.Enums;
using KRT.AccountService.Domain.ValueObjects;

namespace KRT.AccountService.Application.UseCases;

/// <summary>
/// Command to create a new account.
/// </summary>
public class CreateAccountCommand
{
    public string Name { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
}

/// <summary>
/// Handler for creating new accounts.
/// Implements transactional creation with event publishing.
/// </summary>
public class CreateAccountHandler
{
    private readonly IAccountRepository _repository;
    private readonly IEventBus _eventBus;

    public CreateAccountHandler(
        IAccountRepository repository,
        IEventBus eventBus)
    {
        _repository = repository;
        _eventBus = eventBus;
    }

    /// <summary>
    /// Handles account creation with event publishing.
    /// </summary>
    /// <returns>The ID of the created account.</returns>
    /// <exception cref="ArgumentException">When validation fails.</exception>
    public async Task<Guid> HandleAsync(CreateAccountCommand command)
    {
        // Create account aggregate
        var account = new Account(
            id: Guid.NewGuid(),
            name: command.Name,
            cpf: new Cpf(command.Cpf),
            status: AccountStatus.Active
        );

        // Persist account
        await _repository.AddAsync(account);

        // Map and publish event
        var @event = EventMapper.ToCreatedEvent(account);
        await _eventBus.PublishAsync(@event);

        return account.Id;
    }
}

