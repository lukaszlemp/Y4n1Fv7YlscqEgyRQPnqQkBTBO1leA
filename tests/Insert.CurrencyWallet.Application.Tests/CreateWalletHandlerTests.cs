using FluentAssertions;
using Insert.CurrencyWallet.Application.Abstractions;
using Insert.CurrencyWallet.Application.Commands.CreateWallet;
using Insert.CurrencyWallet.Domain;
using Insert.CurrencyWallet.Domain.Entities;
using Insert.CurrencyWallet.Domain.Repository;
using Microsoft.Extensions.Logging;
using Moq;

namespace Insert.CurrencyWallet.Application.Tests;

public class CreateWalletHandlerTests
{
    private readonly Mock<ILoggerFactory> _loggerFactoryMock;

    public CreateWalletHandlerTests()
    {
        _loggerFactoryMock = new Mock<ILoggerFactory>();
        var loggerMock = new Mock<ILogger<CreateWalletHandler>>();
        _loggerFactoryMock
            .Setup(f => f.CreateLogger<CreateWalletHandler>())
            .Returns(loggerMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldCreateWallet_WhenNameDoesNotExist()
    {
        var walletRepositoryMock = new Mock<IWalletRepository>();
        var unitOfWorkMock = new Mock<IUnitOfWork>();

        walletRepositoryMock
            .Setup(r => r.CheckWalletExists(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        walletRepositoryMock
            .Setup(r => r.Add(It.IsAny<Wallet>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        unitOfWorkMock
            .Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.FromResult(1));
      

        var handler = new CreateWalletHandler(walletRepositoryMock.Object, unitOfWorkMock.Object, _loggerFactoryMock.Object);
        var command = new CreateWalletCommand("W1");

        var response = await handler.Handle(command, CancellationToken.None);

        response.Should().NotBeNull();
        response.WalletId.Should().Be(0); 
        walletRepositoryMock.Verify(r => r.CheckWalletExists("W1", It.IsAny<CancellationToken>()), Times.Once);
        walletRepositoryMock.Verify(r => r.Add(It.IsAny<Wallet>(), It.IsAny<CancellationToken>()), Times.Once);
        unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrowDomainException_WhenWalletAlreadyExists()
    {
        var walletRepositoryMock = new Mock<IWalletRepository>();
        var unitOfWorkMock = new Mock<IUnitOfWork>();

        walletRepositoryMock
            .Setup(r => r.CheckWalletExists(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var handler = new CreateWalletHandler(walletRepositoryMock.Object, unitOfWorkMock.Object, _loggerFactoryMock.Object);
        var command = new CreateWalletCommand("ExistingWallet");


        Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);


        await act.Should().ThrowAsync<DomainException>();

        walletRepositoryMock.Verify(r => r.Add(It.IsAny<Wallet>(), It.IsAny<CancellationToken>()), Times.Never);
        unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}