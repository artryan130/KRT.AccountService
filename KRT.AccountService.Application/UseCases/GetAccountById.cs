using KRT.AccountService.Application.Cache;
using KRT.AccountService.Application.Interfaces;
using KRT.AccountService.Domain.Entities;

namespace KRT.AccountService.Application.UseCases;

/// <summary>
/// Query to retrieve an account by ID.
/// </summary>
public class GetAccountByIdQuery
{
    public Guid Id { get; set; }
}

/// <summary>
/// Handler for retrieving accounts by ID with read-through cache.
/// Implements cache-aside pattern for performance.
/// </summary>
public class GetAccountByIdHandler
{
    private readonly IAccountRepository _repository;
    private readonly ICacheService _cacheService;
    private static readonly TimeSpan CacheTtl = TimeSpan.FromDays(1);

    public GetAccountByIdHandler(
        IAccountRepository repository,
        ICacheService cacheService)
    {
        _repository = repository;
        _cacheService = cacheService;
    }

    /// <summary>
    /// Handles account retrieval with read-through cache.
    /// </summary>
    /// <returns>The account if found; null otherwise.</returns>
    public async Task<Account?> HandleAsync(GetAccountByIdQuery query)
    {
        var cacheKey = CacheKeys.AccountById(query.Id);

        // Try to get from cache
        var cachedAccount = await _cacheService.GetAsync<Account>(cacheKey);
        if (cachedAccount != null)
        {
            return cachedAccount;
        }

        // Fallback to repository
        var account = await _repository.GetByIdAsync(query.Id);

        if (account != null)
        {
            // Cache the account
            await _cacheService.SetAsync(cacheKey, account, CacheTtl);
        }

        return account;
    }
}

