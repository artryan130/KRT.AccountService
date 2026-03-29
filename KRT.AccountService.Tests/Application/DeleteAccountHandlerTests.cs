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
        var eventBusMock = new Mock<IEventBus>();
        var handler = new DeleteAccountHandler(repoMock.Object, eventBusMock.Object);
        var id = Guid.NewGuid();
        var command = new DeleteAccountCommand { Id = id };

        await handler.HandleAsync(command);

        repoMock.Verify(r => r.DeleteAsync(id), Times.Once);
        eventBusMock.Verify(e => e.PublishAsync(It.IsAny<KRT.AccountService.Domain.Events.DomainEvent>()), Times.Once);
    }
}
