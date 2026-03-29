using KRT.AccountService.Application.Interfaces;
using KRT.AccountService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace KRT.AccountService.Infrastructure.Persistence.Repositories;

/// <summary>
/// Account repository implementation using Entity Framework Core.
/// Manages persistence operations for Account aggregates.
/// </summary>
public class AccountRepository : IAccountRepository
{
    private readonly AccountDbContext _context;
    private readonly ILogger<AccountRepository> _logger;

    public AccountRepository(AccountDbContext context, ILogger<AccountRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Retrieves an account by its ID.
    /// </summary>
    public async Task<Account?> GetByIdAsync(Guid id)
    {
        _logger.LogDebug("Querying account with ID: {AccountId}", id);

        var account = await _context.Accounts.FindAsync(id);

        if (account == null)
        {
            _logger.LogDebug("Account not found: {AccountId}", id);
            return null;
        }

        _logger.LogDebug("Account found: {AccountId}", id);
        return account;
    }

    /// <summary>
    /// Retrieves all accounts.
    /// </summary>
    public async Task<List<Account>> GetAllAsync()
    {
        _logger.LogDebug("Querying all accounts");

        var accounts = await _context.Accounts.ToListAsync();

        _logger.LogInformation("Retrieved {AccountCount} accounts", accounts.Count);
        return accounts;
    }

    /// <summary>
    /// Creates a new account.
    /// </summary>
    /// <exception cref="DbUpdateException">When database operation fails.</exception>
    public async Task AddAsync(Account account)
    {
        _logger.LogInformation("Adding new account: {AccountId}", account.Id);

        try
        {
            await _context.Accounts.AddAsync(account);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Account successfully persisted: {AccountId}", account.Id);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database error while adding account: {AccountId}", account.Id);
            throw;
        }
    }

    /// <summary>
    /// Updates an existing account.
    /// </summary>
    /// <exception cref="DbUpdateException">When database operation fails.</exception>
    public async Task UpdateAsync(Account account)
    {
        _logger.LogInformation("Updating account: {AccountId}", account.Id);

        try
        {
            _context.Accounts.Update(account);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Account successfully updated: {AccountId}", account.Id);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database error while updating account: {AccountId}", account.Id);
            throw;
        }
    }

    /// <summary>
    /// Deletes an account by its ID.
    /// </summary>
    /// <exception cref="DbUpdateException">When database operation fails.</exception>
    public async Task DeleteAsync(Guid id)
    {
        _logger.LogInformation("Deleting account: {AccountId}", id);

        try
        {
            var entity = await _context.Accounts.FindAsync(id);

            if (entity == null)
            {
                _logger.LogWarning("Account not found for deletion: {AccountId}", id);
                return;
            }

            _context.Accounts.Remove(entity);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Account successfully deleted: {AccountId}", id);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database error while deleting account: {AccountId}", id);
            throw;
        }
    }
}
