using KRT.AccountService.Application.UseCases;
using KRT.AccountService.Application.Interfaces;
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
        var account = new KRT.AccountService.Domain.Entities.Account(
            id, 
            "Test Account", 
            new KRT.AccountService.Domain.ValueObjects.Cpf("52998224725"), 
            KRT.AccountService.Domain.Enums.AccountStatus.Active);
        
        repoMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(account);
        
        var handler = new DeleteAccountHandler(repoMock.Object, cacheMock.Object, eventBusMock.Object);
        var command = new DeleteAccountCommand { Id = id };

        await handler.HandleAsync(command);

        repoMock.Verify(r => r.DeleteAsync(id), Times.Once);
        cacheMock.Verify(c => c.RemoveAsync(It.IsAny<string>()), Times.Once);
        eventBusMock.Verify(e => e.PublishAsync(It.IsAny<KRT.AccountService.Domain.Events.DomainEvent>()), Times.Once);
    }
}

