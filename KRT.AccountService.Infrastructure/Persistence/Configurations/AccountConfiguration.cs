using KRT.AccountService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using KRT.AccountService.Domain.Enums;

namespace KRT.AccountService.Infrastructure.Persistence.Configurations;

public class AccountConfiguration : IEntityTypeConfiguration<KRT.AccountService.Domain.Entities.Account>
{
    public void Configure(EntityTypeBuilder<KRT.AccountService.Domain.Entities.Account> builder)
    {
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Name).IsRequired().HasMaxLength(100);
        builder.OwnsOne(a => a.Cpf, cpf =>
        {
            cpf.Property(c => c.Value).IsRequired().HasMaxLength(11).HasColumnName("Cpf");
        });
        builder.Property(a => a.Status)
            .HasConversion<int>()
            .IsRequired();
        builder.ToTable("Accounts");
    }
}
