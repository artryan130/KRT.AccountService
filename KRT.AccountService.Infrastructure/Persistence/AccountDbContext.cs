using KRT.AccountService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace KRT.AccountService.Infrastructure.Persistence;

public class AccountDbContext : DbContext
{
    public DbSet<KRT.AccountService.Domain.Entities.Account> Accounts => Set<KRT.AccountService.Domain.Entities.Account>();

    public AccountDbContext(DbContextOptions<AccountDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AccountDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
