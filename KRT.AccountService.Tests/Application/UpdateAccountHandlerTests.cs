using KRT.AccountService.Application.UseCases;
using KRT.AccountService.Domain.ValueObjects;
using KRT.AccountService.Application.Interfaces;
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
        var account = new KRT.AccountService.Domain.Entities.Account(
            Guid.NewGuid(), 
            "Old", 
            new Cpf("52998224725"), 
            KRT.AccountService.Domain.Enums.AccountStatus.Active);
        
        repoMock.Setup(r => r.GetByIdAsync(account.Id)).ReturnsAsync(account);
        
        var handler = new UpdateAccountHandler(repoMock.Object, cacheMock.Object, eventBusMock.Object);
        var command = new UpdateAccountCommand { Id = account.Id, Name = "New", Cpf = "39053344705" };

        await handler.HandleAsync(command);

        Assert.Equal("New", account.Name);
        Assert.Equal("39053344705", account.Cpf.Value);
        repoMock.Verify(r => r.UpdateAsync(account), Times.Once);
        cacheMock.Verify(c => c.RemoveAsync(It.IsAny<string>()), Times.Once);
        eventBusMock.Verify(e => e.PublishAsync(It.IsAny<KRT.AccountService.Domain.Events.DomainEvent>()), Times.Once);
    }
}

