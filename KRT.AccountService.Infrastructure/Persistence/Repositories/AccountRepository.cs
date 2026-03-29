using KRT.AccountService.Application.Interfaces;
using KRT.AccountService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace KRT.AccountService.Infrastructure.Persistence.Repositories;

public class AccountRepository : IAccountRepository
{
    private readonly AccountDbContext _context;
    public AccountRepository(AccountDbContext context)
    {
        _context = context;
    }

    public async Task<KRT.AccountService.Domain.Entities.Account?> GetByIdAsync(Guid id)
    {
        return await _context.Accounts.FindAsync(id);
    }

    public async Task<List<KRT.AccountService.Domain.Entities.Account>> GetAllAsync()
    {
        return await _context.Accounts.ToListAsync();
    }

    public async Task AddAsync(KRT.AccountService.Domain.Entities.Account account)
    {
        await _context.Accounts.AddAsync(account);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(KRT.AccountService.Domain.Entities.Account account)
    {
        _context.Accounts.Update(account);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var entity = await _context.Accounts.FindAsync(id);
        if (entity != null)
        {
            _context.Accounts.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
