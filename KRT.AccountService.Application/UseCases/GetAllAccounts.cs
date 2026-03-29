using KRT.AccountService.Application.Cache;
using KRT.AccountService.Application.Interfaces;
using KRT.AccountService.Domain.Entities;

namespace KRT.AccountService.Application.UseCases;

/// <summary>
/// Query to retrieve all accounts.
/// </summary>
public class GetAllAccountsQuery { }

/// <summary>
/// Handler for retrieving all accounts.
/// Implements cache-aside pattern for better performance.
/// </summary>
public class GetAllAccountsHandler
{
    private readonly IAccountRepository _repository;
    private readonly ICacheService _cacheService;
    private static readonly TimeSpan CacheTtl = TimeSpan.FromHours(1);

    public GetAllAccountsHandler(
        IAccountRepository repository,
        ICacheService cacheService)
    {
        _repository = repository;
        _cacheService = cacheService;
    }

    /// <summary>
    /// Handles retrieval of all accounts with cache support.
    /// </summary>
    /// <returns>List of all accounts.</returns>
    public async Task<List<Account>> HandleAsync(GetAllAccountsQuery query)
    {
        var cacheKey = CacheKeys.AllAccounts;

        // Try to get from cache
        var cachedAccounts = await _cacheService.GetAsync<List<Account>>(cacheKey);
        if (cachedAccounts != null && cachedAccounts.Count > 0)
        {
            return cachedAccounts;
        }

        // Fallback to repository
        var accounts = await _repository.GetAllAsync();

        if (accounts.Count > 0)
        {
            // Cache the accounts list
            await _cacheService.SetAsync(cacheKey, accounts, CacheTtl);
        }

        return accounts;
    }
}
