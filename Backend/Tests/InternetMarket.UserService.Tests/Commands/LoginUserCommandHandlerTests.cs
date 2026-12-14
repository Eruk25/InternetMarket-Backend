using InternetMarket.UserService.Application.Abstractions.PasswordHasher;
using InternetMarket.UserService.Application.Abstractions.Repositories;
using InternetMarket.UserService.Application.Abstractions.TokenGenerator;
using InternetMarket.UserService.Application.Users.Login;
using InternetMarket.UserService.Domain.Entities;
using InternetMarket.UserService.Domain.ValueObjects;
using Moq;

namespace InternetMarket.UserService.Tests.Commands;

public class LoginUserCommandHandlerTests
{
    private readonly Mock<IUserRepository> _userRepository = new();
    private readonly Mock<IPasswordHasher> _passwordHasher = new();
    private readonly Mock<ITokenGenerator> _tokenGenerator = new();

    [Fact]
    public async Task Handle_ShouldReturnJwt_WhenCredentialsAreValidAsync()
    {
        var command = CreateCommand();
        var user = CreateUser();

        _userRepository
            .Setup(x => x.GetByEmailAsync(It.Is<Email>(email =>
                email.Value == command.Email)))
            .ReturnsAsync(user);

        _passwordHasher
            .Setup(x => x.VerifyPassword(command.Password, user.Password.Value))
            .Returns(true);

        _tokenGenerator
            .Setup(x => x.GenerateToken(user))
            .Returns("jwt-token");

        var handler = CreateHandler();

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.Equal("jwt-token", result);

        _tokenGenerator.Verify(x => x.GenerateToken(user), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrow_WhenCredentialsAreInvalidAsync()
    {

        var command = CreateCommand();
        User? user = null;

        _userRepository
            .Setup(x => x.GetByEmailAsync(It.Is<Email>(email => email.Value == command.Email)))
            .ReturnsAsync(user);

        var handler = CreateHandler();

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => handler.Handle(command, CancellationToken.None));

        Assert.Equal("Invalid credentials", exception.Message);

        _tokenGenerator.Verify(x => x.GenerateToken(It.IsAny<User>()), Times.Never);
    }

    private User CreateUser()
    {
        return new User(
            new FullName("FirstName", "LastName"),
            Email.Create("example@gmail.com"),
            Password.Create("hashed-password")
        );
    }

    private LoginUserCommandHandler CreateHandler()
    {
        return new LoginUserCommandHandler(
            _userRepository.Object,
            _passwordHasher.Object,
            _tokenGenerator.Object);
    }
    private LoginUserCommand CreateCommand()
    {
        return new LoginUserCommand("example@gmail.com", "password123!");
    }
}