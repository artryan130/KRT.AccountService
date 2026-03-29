namespace KRT.AccountService.Application.Cache;

/// <summary>
/// Centralizes cache key generation for consistent naming across the application.
/// </summary>
public static class CacheKeys
{
    private const string AccountPrefix = "account";

    /// <summary>
    /// Generates cache key for account by ID.
    /// </summary>
    public static string AccountById(Guid id) => $"{AccountPrefix}:{id}";

    /// <summary>
    /// Generates cache key for all accounts.
    /// </summary>
    public static string AllAccounts => $"{AccountPrefix}:all";
}
