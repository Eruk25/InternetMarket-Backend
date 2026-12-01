using Castle.DynamicProxy;
using InternetMarket.Contracts.Events;
using InternetMarket.UserService.Application.Abstractions.EmailVerificationLinkFactory;
using InternetMarket.UserService.Application.Abstractions.PasswordHasher;
using InternetMarket.UserService.Application.Abstractions.Repositories;
using InternetMarket.UserService.Application.Abstractions.UnitOfWork;
using InternetMarket.UserService.Application.Users.Register;
using InternetMarket.UserService.Domain.Entities;
using InternetMarket.UserService.Domain.ValueObjects;
using MassTransit;
using Moq;

namespace InternetMarket.UserService.Tests;

public class RegisterUserCommandHandlerTests
{
    private readonly Mock<IUserRepository> _repository = new();
    private readonly Mock<IPasswordHasher> _passwordHasher = new();
    private readonly Mock<IEmailVerificationTokenRepository> _emailVerificationTokenRepository = new();
    private readonly Mock<IRegistrationEmailVerificationLinkFactory> _emailVerificationLinkFactory = new();
    private readonly Mock<IPublishEndpoint> _publishEndpoint = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    [Fact]
    public async Task Handle_ShouldCreateUser_WhenEmailIsNotTakenAsync()
    {
        var command = new RegisterUserCommand(
            "firstName",
            "lastName",
            "example@gmail.com",
            "password123!");

        _repository
            .Setup(x => x.ExistsByEmailAsync(
            Email.Create(command.Email), It.IsAny<CancellationToken>()))
        .ReturnsAsync(false);

        _passwordHasher
            .Setup(x => x.HashPassword(command.Password))
            .Returns("hashed-password");

        var handler = new RegisterUserCommandHandler(
            _repository.Object,
            _passwordHasher.Object,
            _emailVerificationTokenRepository.Object,
            _emailVerificationLinkFactory.Object,
            _publishEndpoint.Object, _unitOfWork.Object);

        await handler.Handle(command, CancellationToken.None);

        _passwordHasher.Verify(x => x.HashPassword(command.Password), Times.Once);

        _repository.Verify(x => x.CreateAsync(It.IsAny<User>()), Times.Once);

        _unitOfWork.Verify(x => x.SaveChangesAsync(), Times.Once);

        _publishEndpoint.Verify(x => x.Publish(It.IsAny<UserRegistered>()), Times.Once);

    }
}
