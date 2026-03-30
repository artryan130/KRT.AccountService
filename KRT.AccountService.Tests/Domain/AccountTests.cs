using KRT.AccountService.Domain.Entities;
using KRT.AccountService.Domain.Enums;
using KRT.AccountService.Domain.ValueObjects;
using FluentAssertions;

namespace KRT.AccountService.Tests.Domain;

public class AccountTests
{
    [Fact]
    public void Should_Create_Account()
    {
        var cpf = new Cpf("52998224725");

        var account = new Account(Guid.NewGuid(), "Test", cpf, AccountStatus.Active);

        account.Name.Should().Be("Test");
        account.Cpf.Should().Be(cpf);
        account.Status.Should().Be(AccountStatus.Active);
    }

    [Fact]
    public void Should_Activate_And_Inactivate_Account()
    {
        var account = new Account(Guid.NewGuid(), "Test", new Cpf("52998224725"), AccountStatus.Inactive);

        account.Activate();
        account.Status.Should().Be(AccountStatus.Active);

        account.Inactivate();
        account.Status.Should().Be(AccountStatus.Inactive);
    }

    [Fact]
    public void Should_Update_Account()
    {
        var account = new Account(Guid.NewGuid(), "Test", new Cpf("52998224725"), AccountStatus.Active);

        account.Update("NewName", new Cpf("39053344705"));

        account.Name.Should().Be("NewName");
        account.Cpf.Value.Should().Be("39053344705");
    }

    [Fact]
    public void Should_Not_Allow_Invalid_Cpf_On_Update()
    {
        var account = new Account(Guid.NewGuid(), "Test", new Cpf("52998224725"), AccountStatus.Active);

        var act = () => account.Update("New", new Cpf("123"));

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Should_Maintain_Consistency_After_Multiple_Operations()
    {
        var account = new Account(Guid.NewGuid(), "Test", new Cpf("52998224725"), AccountStatus.Active);

        account.Inactivate();
        account.Activate();
        account.Update("Updated", new Cpf("39053344705"));

        account.Status.Should().Be(AccountStatus.Active);
        account.Name.Should().Be("Updated");
        account.Cpf.Value.Should().Be("39053344705");
    }

    [Fact]
    public void Should_Not_Change_State_When_Activating_Already_Active()
    {
        var account = new Account(Guid.NewGuid(), "Test", new Cpf("52998224725"), AccountStatus.Active);

        account.Activate();

        account.Status.Should().Be(AccountStatus.Active);
    }
}