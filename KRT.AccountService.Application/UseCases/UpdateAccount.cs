using KRT.AccountService.Application.Cache;
using KRT.AccountService.Application.Interfaces;
using KRT.AccountService.Application.Mappers;
using KRT.AccountService.Domain.ValueObjects;

namespace KRT.AccountService.Application.UseCases;

/// <summary>
/// Command to update an existing account.
/// </summary>
public class UpdateAccountCommand
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
}

/// <summary>
/// Handler for updating accounts.
/// Implements transactional update with cache invalidation and event publishing.
/// </summary>
public class UpdateAccountHandler
{
    private readonly IAccountRepository _repository;
    private readonly ICacheService _cacheService;
    private readonly IEventBus _eventBus;

    public UpdateAccountHandler(
        IAccountRepository repository,
        ICacheService cacheService,
        IEventBus eventBus)
    {
        _repository = repository;
        _cacheService = cacheService;
        _eventBus = eventBus;
    }

    /// <summary>
    /// Handles account update with cache invalidation and event publishing.
    /// </summary>
    /// <exception cref="InvalidOperationException">When account is not found.</exception>
    /// <exception cref="ArgumentException">When validation fails.</exception>
    public async Task HandleAsync(UpdateAccountCommand command)
    {
        // Retrieve account
        var account = await _repository.GetByIdAsync(command.Id)
            ?? throw new InvalidOperationException($"Account {command.Id} not found.");

        // Update account aggregate
        account.Update(command.Name, new Cpf(command.Cpf));

        // Persist changes
        await _repository.UpdateAsync(account);

        // Invalidate cache
        var cacheKey = CacheKeys.AccountById(command.Id);
        await _cacheService.RemoveAsync(cacheKey);

        // Map and publish event
        var @event = EventMapper.ToUpdatedEvent(account);
        await _eventBus.PublishAsync(@event);
    }
}

