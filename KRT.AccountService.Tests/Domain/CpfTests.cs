using KRT.AccountService.Domain.ValueObjects;
using Xunit;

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
        Assert.Equal(validCpf, cpf.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("11111111111")]
    [InlineData("123")]
    [InlineData("00000000000")]
    [InlineData("52998224724")]
    public void Should_Throw_On_Invalid_Cpf(string invalidCpf)
    {
        Assert.Throws<ArgumentException>(() => new Cpf(invalidCpf));
    }

    [Fact]
    public void Should_Compare_Cpfs_By_Value()
    {
        var cpf1 = new Cpf("52998224725");
        var cpf2 = new Cpf("52998224725");
        Assert.Equal(cpf1, cpf2);
        Assert.True(cpf1.Equals(cpf2));
        Assert.Equal(cpf1.GetHashCode(), cpf2.GetHashCode());
    }
}
