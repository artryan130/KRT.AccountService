using KRT.AccountService.Application.UseCases;
using KRT.AccountService.Application.Interfaces;
using KRT.AccountService.Domain.Entities;
using KRT.AccountService.Domain.Enums;
using KRT.AccountService.Domain.Events;
using KRT.AccountService.Domain.ValueObjects;
using FluentAssertions;
using Moq;

namespace KRT.AccountService.Tests.Application;

public class DeleteAccountHandlerTests
{
    [Fact]
    public async Task Should_Delete_Account_And_Publish_Event()
    {
        var repoMock = new Mock<IAccountRepository>();
        var cacheMock = new Mock<ICacheService>();
        var eventBusMock = new Mock<IEventBus>();

        var id = Guid.NewGuid();
        var account = new Account(id, "Test", new Cpf("52998224725"), AccountStatus.Active);

        repoMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(account);

        var handler = new DeleteAccountHandler(repoMock.Object, cacheMock.Object, eventBusMock.Object);

        await handler.HandleAsync(new DeleteAccountCommand { Id = id });

        repoMock.Verify(r => r.DeleteAsync(id), Times.Once);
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

        var handler = new DeleteAccountHandler(repoMock.Object, cacheMock.Object, eventBusMock.Object);

        var act = async () => await handler.HandleAsync(new DeleteAccountCommand { Id = Guid.NewGuid() });

        await act.Should().ThrowAsync<Exception>();

        repoMock.Verify(r => r.DeleteAsync(It.IsAny<Guid>()), Times.Never);
        eventBusMock.Verify(e => e.PublishAsync(It.IsAny<DomainEvent>()), Times.Never);
    }

    [Fact]
    public async Task Should_Not_Publish_Event_When_Delete_Fails()
    {
        var repoMock = new Mock<IAccountRepository>();
        var cacheMock = new Mock<ICacheService>();
        var eventBusMock = new Mock<IEventBus>();

        var id = Guid.NewGuid();
        var account = new Account(id, "Test", new Cpf("52998224725"), AccountStatus.Active);

        repoMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(account);
        repoMock.Setup(r => r.DeleteAsync(id)).ThrowsAsync(new Exception());

        var handler = new DeleteAccountHandler(repoMock.Object, cacheMock.Object, eventBusMock.Object);

        var act = async () => await handler.HandleAsync(new DeleteAccountCommand { Id = id });

        await act.Should().ThrowAsync<Exception>();

        eventBusMock.Verify(e => e.PublishAsync(It.IsAny<DomainEvent>()), Times.Never);
    }
}