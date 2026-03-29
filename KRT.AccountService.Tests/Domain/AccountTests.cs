using KRT.AccountService.Domain.Entities;
using KRT.AccountService.Domain.Enums;
using KRT.AccountService.Domain.ValueObjects;
using Xunit;

namespace KRT.AccountService.Tests.Domain;

public class AccountTests
{
    [Fact]
    public void Should_Create_Account()
    {
        var cpf = new Cpf("52998224725");
        var account = new KRT.AccountService.Domain.Entities.Account(Guid.NewGuid(), "Test", cpf, AccountStatus.Active);
        Assert.Equal("Test", account.Name);
        Assert.Equal(cpf, account.Cpf);
        Assert.Equal(AccountStatus.Active, account.Status);
    }

    [Fact]
    public void Should_Activate_And_Inactivate_Account()
    {
        var account = new KRT.AccountService.Domain.Entities.Account(Guid.NewGuid(), "Test", new Cpf("52998224725"), AccountStatus.Inactive);
        account.Activate();
        Assert.Equal(AccountStatus.Active, account.Status);
        account.Inactivate();
        Assert.Equal(AccountStatus.Inactive, account.Status);
    }

    [Fact]
    public void Should_Update_Account()
    {
        var account = new KRT.AccountService.Domain.Entities.Account(Guid.NewGuid(), "Test", new Cpf("52998224725"), AccountStatus.Active);
        account.Update("NewName", new Cpf("39053344705"));
        Assert.Equal("NewName", account.Name);
        Assert.Equal("39053344705", account.Cpf.Value);
    }
}
