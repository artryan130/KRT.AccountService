using KRT.AccountService.Application.UseCases;
using KRT.AccountService.Application.Interfaces;
using KRT.AccountService.Domain.Entities;
using KRT.AccountService.Domain.Enums;
using KRT.AccountService.Domain.Events;
using KRT.AccountService.Domain.ValueObjects;
using FluentAssertions;
using Moq;

namespace KRT.AccountService.Tests.Application;

public class UpdateAccountHandlerTests
{
    [Fact]
    public async Task Should_Update_Account_And_Publish_Event()
    {
        var repoMock = new Mock<IAccountRepository>();
        var cacheMock = new Mock<ICacheService>();
        var eventBusMock = new Mock<IEventBus>();

        var account = new Account(Guid.NewGuid(), "Old", new Cpf("52998224725"), AccountStatus.Active);

        repoMock.Setup(r => r.GetByIdAsync(account.Id)).ReturnsAsync(account);

        var handler = new UpdateAccountHandler(repoMock.Object, cacheMock.Object, eventBusMock.Object);

        var command = new UpdateAccountCommand
        {
            Id = account.Id,
            Name = "New",
            Cpf = "39053344705"
        };

        await handler.HandleAsync(command);

        account.Name.Should().Be("New");
        account.Cpf.Value.Should().Be("39053344705");

        repoMock.Verify(r => r.UpdateAsync(account), Times.Once);
        cacheMock.Verify(c => c.RemoveAsync(It.IsAny<string>()), Times.Once);
        eventBusMock.Verify(e => e.PublishAsync(It.IsAny<DomainEvent>()), Times.Once);
    }

    [Fact]
    public async Task Should_Throw_When_Account_Not_Found()
    {
        var repoMock = new Mock<IAccountRepository>();
        var cacheMock = new Mock<ICacheService>();
        var eventBusMock = new Mock<IEventBus>();

        repoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync((Account)null);

        var handler = new UpdateAccountHandler(repoMock.Object, cacheMock.Object, eventBusMock.Object);

        var command = new UpdateAccountCommand
        {
            Id = Guid.NewGuid(),
            Name = "New",
            Cpf = "52998224725"
        };

        var act = async () => await handler.HandleAsync(command);

        await act.Should().ThrowAsync<Exception>();

        repoMock.Verify(r => r.UpdateAsync(It.IsAny<Account>()), Times.Never);
        eventBusMock.Verify(e => e.PublishAsync(It.IsAny<DomainEvent>()), Times.Never);
    }

    [Fact]
    public async Task Should_Throw_When_Cpf_Is_Invalid()
    {
        var repoMock = new Mock<IAccountRepository>();
        var cacheMock = new Mock<ICacheService>();
        var eventBusMock = new Mock<IEventBus>();

        var account = new Account(Guid.NewGuid(), "Old", new Cpf("52998224725"), AccountStatus.Active);

        repoMock.Setup(r => r.GetByIdAsync(account.Id)).ReturnsAsync(account);

        var handler = new UpdateAccountHandler(repoMock.Object, cacheMock.Object, eventBusMock.Object);

        var command = new UpdateAccountCommand
        {
            Id = account.Id,
            Name = "New",
            Cpf = "123"
        };

        var act = async () => await handler.HandleAsync(command);

        await act.Should().ThrowAsync<ArgumentException>();

        eventBusMock.Verify(e => e.PublishAsync(It.IsAny<DomainEvent>()), Times.Never);
    }

    [Fact]
    public async Task Should_Not_Publish_Event_When_Update_Fails()
    {
        var repoMock = new Mock<IAccountRepository>();
        var cacheMock = new Mock<ICacheService>();
        var eventBusMock = new Mock<IEventBus>();

        var account = new Account(Guid.NewGuid(), "Old", new Cpf("52998224725"), AccountStatus.Active);

        repoMock.Setup(r => r.GetByIdAsync(account.Id)).ReturnsAsync(account);
        repoMock.Setup(r => r.UpdateAsync(account)).ThrowsAsync(new Exception());

        var handler = new UpdateAccountHandler(repoMock.Object, cacheMock.Object, eventBusMock.Object);

        var command = new UpdateAccountCommand
        {
            Id = account.Id,
            Name = "New",
            Cpf = "39053344705"
        };

        var act = async () => await handler.HandleAsync(command);

        await act.Should().ThrowAsync<Exception>();

        eventBusMock.Verify(e => e.PublishAsync(It.IsAny<DomainEvent>()), Times.Never);
    }
}