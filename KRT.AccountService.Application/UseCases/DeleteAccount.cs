using KRT.AccountService.Application.Cache;
using KRT.AccountService.Application.Interfaces;
using KRT.AccountService.Application.Mappers;

namespace KRT.AccountService.Application.UseCases;

/// <summary>
/// Command to delete an account.
/// </summary>
public class DeleteAccountCommand
{
    public Guid Id { get; set; }
}

/// <summary>
/// Handler for deleting accounts.
/// Implements transactional deletion with cache invalidation and event publishing.
/// </summary>
public class DeleteAccountHandler
{
    private readonly IAccountRepository _repository;
    private readonly ICacheService _cacheService;
    private readonly IEventBus _eventBus;

    public DeleteAccountHandler(
        IAccountRepository repository,
        ICacheService cacheService,
        IEventBus eventBus)
    {
        _repository = repository;
        _cacheService = cacheService;
        _eventBus = eventBus;
    }

    /// <summary>
    /// Handles account deletion with cache invalidation and event publishing.
    /// </summary>
    /// <exception cref="InvalidOperationException">When account is not found.</exception>
    public async Task HandleAsync(DeleteAccountCommand command)
    {
        // Verify account exists before deletion
        var account = await _repository.GetByIdAsync(command.Id)
            ?? throw new InvalidOperationException($"Account {command.Id} not found.");

        // Delete account
        await _repository.DeleteAsync(command.Id);

        // Invalidate cache
        var cacheKey = CacheKeys.AccountById(command.Id);
        await _cacheService.RemoveAsync(cacheKey);

        // Map and publish event
        var @event = EventMapper.ToDeletedEvent(command.Id);
        await _eventBus.PublishAsync(@event);
    }
}
