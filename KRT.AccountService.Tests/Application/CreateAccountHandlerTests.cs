using KRT.AccountService.Application.UseCases;
using KRT.AccountService.Application.Interfaces;
using KRT.AccountService.Domain.Entities;
using KRT.AccountService.Domain.Events;
using FluentAssertions;
using Moq;

namespace KRT.AccountService.Tests.Application;

public class CreateAccountHandlerTests
{
    [Fact]
    public async Task Should_Create_Account_And_Publish_Event()
    {
        var repoMock = new Mock<IAccountRepository>();
        var eventBusMock = new Mock<IEventBus>();

        var handler = new CreateAccountHandler(repoMock.Object, eventBusMock.Object);

        var command = new CreateAccountCommand
        {
            Name = "Test",
            Cpf = "52998224725"
        };

        var id = await handler.HandleAsync(command);

        id.Should().NotBe(Guid.Empty);

        repoMock.Verify(r => r.AddAsync(It.Is<Account>(
            a => a.Name == "Test" && a.Cpf.Value == "52998224725"
        )), Times.Once);

        eventBusMock.Verify(e => e.PublishAsync(It.IsAny<DomainEvent>()), Times.Once);
    }

    [Fact]
    public async Task Should_Throw_When_Cpf_Is_Invalid()
    {
        var repoMock = new Mock<IAccountRepository>();
        var eventBusMock = new Mock<IEventBus>();

        var handler = new CreateAccountHandler(repoMock.Object, eventBusMock.Object);

        var command = new CreateAccountCommand
        {
            Name = "Test",
            Cpf = "123"
        };

        var act = async () => await handler.HandleAsync(command);

        await act.Should().ThrowAsync<ArgumentException>();

        eventBusMock.Verify(e => e.PublishAsync(It.IsAny<DomainEvent>()), Times.Never);
    }

    [Fact]
    public async Task Should_Not_Publish_Event_When_Repository_Fails()
    {
        var repoMock = new Mock<IAccountRepository>();
        var eventBusMock = new Mock<IEventBus>();

        repoMock.Setup(r => r.AddAsync(It.IsAny<Account>()))
                .ThrowsAsync(new Exception("DB Error"));

        var handler = new CreateAccountHandler(repoMock.Object, eventBusMock.Object);

        var command = new CreateAccountCommand
        {
            Name = "Test",
            Cpf = "52998224725"
        };

        var act = async () => await handler.HandleAsync(command);

        await act.Should().ThrowAsync<Exception>();

        eventBusMock.Verify(e => e.PublishAsync(It.IsAny<DomainEvent>()), Times.Never);
    }
}