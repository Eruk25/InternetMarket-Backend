using InternetMarket.UserService.Application.Abstractions.Repositories;
using InternetMarket.UserService.Application.Users.Delete;
using InternetMarket.UserService.Domain.Entities;
using InternetMarket.UserService.Domain.ValueObjects;
using Moq;

namespace InternetMarket.UserService.Tests.Commands;

public class DeleteUserCommandHandlerTests
{
    private readonly Mock<IUserRepository> _userRepository = new();

    [Fact]
    public async Task Handle_ShouldDeleteUser_WhenIdIsExistsAsync()
    {
        var command = CreateCommand();
        var user = CreateUser();

        _userRepository
            .Setup(x => x.GetByIdAsync(It.Is<Guid>(guid => guid == command.Id)))
            .ReturnsAsync(user);

        var handler = CreateHandler();

        await handler.Handle(command, CancellationToken.None);

        _userRepository.Verify(x => x.DeleteAsync(user), Times.Once);

    }

    [Fact]
    public async Task Handle_ShouldThrow_WhenIdNotExistsAsync()
    {

        var command = CreateCommand();

        User? user = null;

        _userRepository
            .Setup(x => x.GetByIdAsync(It.Is<Guid>(guid => guid == command.Id)))
            .ReturnsAsync(user);

        var handler = CreateHandler();

        var exception = await Assert.ThrowsAsync<KeyNotFoundException>(
            () => handler.Handle(command, CancellationToken.None));

        Assert.Equal($"User with id {command.Id} not found", exception.Message);

        _userRepository.Verify(x => x.DeleteAsync(It.IsAny<User>()), Times.Never);
    }

    private DeleteUserCommandHandler CreateHandler()
    {
        return new DeleteUserCommandHandler(_userRepository.Object);
    }
    private DeleteUserCommand CreateCommand()
    {
        return new DeleteUserCommand(Guid.NewGuid());
    }

    private User CreateUser()
    {
        return new User(
            new FullName("FirstName", "LastName"),
            Email.Create("example@gmail.com"),
            Password.Create("hashed-password")
        );
    }
}