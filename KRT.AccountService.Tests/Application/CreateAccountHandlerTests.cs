using KRT.AccountService.Application.UseCases;
using KRT.AccountService.Domain.Entities;
using KRT.AccountService.Domain.Enums;
using KRT.AccountService.Domain.ValueObjects;
using KRT.AccountService.Application.Interfaces;
using Moq;
using Xunit;

namespace KRT.AccountService.Tests.Application;

public class CreateAccountHandlerTests
{
    [Fact]
    public async Task Should_Create_Account_And_Publish_Event()
    {
        var repoMock = new Mock<IAccountRepository>();
        var eventBusMock = new Mock<IEventBus>();
        var handler = new CreateAccountHandler(repoMock.Object, eventBusMock.Object);
        var command = new CreateAccountCommand { Name = "Test", Cpf = "52998224725" };

        var id = await handler.HandleAsync(command);

        repoMock.Verify(r => r.AddAsync(It.Is<KRT.AccountService.Domain.Entities.Account>(a => a.Name == "Test" && a.Cpf.Value == "52998224725")), Times.Once);
        eventBusMock.Verify(e => e.PublishAsync(It.IsAny<KRT.AccountService.Domain.Events.DomainEvent>()), Times.Once);
        Assert.NotEqual(Guid.Empty, id);
    }
}
