using System.Runtime.CompilerServices;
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
        var command = CreateCommand();

        _repository
            .Setup(x => x.ExistsByEmailAsync(
             It.Is<Email>(email => email.Value == command.Email), It.IsAny<CancellationToken>()))
        .ReturnsAsync(false);

        _passwordHasher
            .Setup(x => x.HashPassword(command.Password))
            .Returns("hashed-password");

        _emailVerificationLinkFactory
            .Setup(x => x.GenerateLink(It.IsAny<EmailVerificationToken>()))
            .Returns("https://localhost:3000/verify-email?token=123e4567-e89b-12d3-a456-426614174000");

        var handler = CreateHandler();

        await handler.Handle(command, CancellationToken.None);

        _passwordHasher.Verify(x => x.HashPassword(command.Password), Times.Once);

        _repository.Verify(x =>
            x.CreateAsync(
                It.Is<User>(user =>
                    user.Email.Value == command.Email &&
                    user.FullName.FirstName == command.FirstName &&
                    user.FullName.LastName == command.LastName)),
            Times.Once);

        _emailVerificationLinkFactory.Verify(x => x.GenerateLink(It.IsAny<EmailVerificationToken>()), Times.Once);

        _emailVerificationTokenRepository.Verify(x => x.CreateAsync(It.IsAny<EmailVerificationToken>()), Times.Once);

        _unitOfWork.Verify(x => x.SaveChangesAsync(), Times.Once);

        _publishEndpoint.Verify(x =>
            x.Publish(It.Is<UserRegistered>(e =>
                e.Email == command.Email &&
                e.FirstName == command.FirstName &&
                e.LastName == command.LastName &&
                !string.IsNullOrEmpty(e.VerificationLink))),
            Times.Once);

    }

    [Fact]
    public async Task Handle_ShouldThrow_WhenEmailIsTakenAsync()
    {
        var command = CreateCommand();

        _repository
            .Setup(x => x.ExistsByEmailAsync(
                It.Is<Email>(email => email.Value == command.Email), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var handler = CreateHandler();

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
        () => handler.Handle(command, CancellationToken.None));

        Assert.Equal("Email already exists", exception.Message);

        _passwordHasher.Verify(x => x.HashPassword(It.IsAny<string>()), Times.Never);

        _repository.Verify(x => x.CreateAsync(It.IsAny<User>()), Times.Never);

        _emailVerificationLinkFactory.Verify(x => x.GenerateLink(It.IsAny<EmailVerificationToken>()), Times.Never);

        _emailVerificationTokenRepository.Verify(x => x.CreateAsync(It.IsAny<EmailVerificationToken>()), Times.Never);

        _unitOfWork.Verify(x => x.SaveChangesAsync(), Times.Never);

        _publishEndpoint.Verify(x => x.Publish(It.IsAny<UserRegistered>()), Times.Never);
    }


    private RegisterUserCommand CreateCommand()
    {
        return new RegisterUserCommand(
            "firstName",
            "lastName",
            "example@gmail.com",
            "password123!");
    }
    private RegisterUserCommandHandler CreateHandler()
    {
        return new RegisterUserCommandHandler(
            _repository.Object,
            _passwordHasher.Object,
            _emailVerificationTokenRepository.Object,
            _emailVerificationLinkFactory.Object,
            _publishEndpoint.Object, _unitOfWork.Object);
    }
}
