using KRT.AccountService.Domain.ValueObjects;
using FluentAssertions;

namespace KRT.AccountService.Tests.Domain;

public class CpfTests
{
    [Theory]
    [InlineData("52998224725")]
    [InlineData("39053344705")]
    [InlineData("12345678909")]
    public void Should_Create_Valid_Cpf(string validCpf)
    {
        var cpf = new Cpf(validCpf);

        cpf.Value.Should().Be(validCpf);
    }

    [Theory]
    [InlineData("")]
    [InlineData("11111111111")]
    [InlineData("123")]
    [InlineData("00000000000")]
    [InlineData("52998224724")]
    public void Should_Throw_On_Invalid_Cpf(string invalidCpf)
    {
        var act = () => new Cpf(invalidCpf);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Should_Compare_Cpfs_By_Value()
    {
        var cpf1 = new Cpf("52998224725");
        var cpf2 = new Cpf("52998224725");

        cpf1.Should().Be(cpf2);
        cpf1.Equals(cpf2).Should().BeTrue();
        cpf1.GetHashCode().Should().Be(cpf2.GetHashCode());
    }

    [Fact]
    public void Should_Not_Be_Equal_When_Values_Are_Different()
    {
        var cpf1 = new Cpf("52998224725");
        var cpf2 = new Cpf("39053344705");

        cpf1.Should().NotBe(cpf2);
    }

    [Fact]
    public void Should_Be_Immutable()
    {
        var cpf = new Cpf("52998224725");

        var value = cpf.Value;

        value.Should().Be("52998224725");
    }
}