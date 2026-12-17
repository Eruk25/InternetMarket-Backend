using InternetMarket.UserService.Application.Abstractions.Repositories;
using InternetMarket.UserService.Application.Abstractions.UnitOfWork;
using InternetMarket.UserService.Application.Users.Update.UpdateUserProfile;
using InternetMarket.UserService.Domain.Entities;
using InternetMarket.UserService.Domain.ValueObjects;
using Moq;

namespace InternetMarket.UserService.Tests.Commands;

public class UpdateUserProfileCommandHandlerTests
{
    private readonly Mock<IUserRepository> _userRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    [Fact]
    public async Task Handle_ShouldUpdateUserProfile_WhenCredentialsAreValidAsync()
    {
        var user = CreateUser();
        var command = CreateCommand(user.Id, "newFirstName", "newSecondName");

        _userRepository
            .Setup(x => x.GetByIdAsync(command.Id))
            .ReturnsAsync(user);

        var handler = CreateHandler();
        await handler.Handle(command, CancellationToken.None);

        Assert.Multiple(
            () => Assert.Equal(command.FirstName, user.FullName.FirstName),
            () => Assert.Equal(command.LastName, user.FullName.LastName)
        );

        _userRepository.Verify(x => x.UpdateAsync(user), Times.Once);
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once());

    }

    [Fact]
    public async Task Handle_ShouldThrow_WhenUserIsNullAsync()
    {
        var user = CreateUser();
        var command = CreateCommand(user.Id, "newFirstName", "newSecondName");

        _userRepository
            .Setup(x => x.GetByIdAsync(command.Id))
            .ReturnsAsync((User?)null);

        var handler = CreateHandler();

        await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(command, CancellationToken.None));

        _userRepository.Verify(x => x.UpdateAsync(It.IsAny<User>()), Times.Never);
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldThrow_WhenCredentialsAreNullAsync()
    {
        var user = CreateUser();
        var command = CreateCommand(user.Id, null, null);

        _userRepository
            .Setup(x => x.GetByIdAsync(command.Id))
            .ReturnsAsync(user);

        var handler = CreateHandler();

        await Assert.ThrowsAsync<ArgumentException>(() => handler.Handle(command, CancellationToken.None));

        _userRepository.Verify(x => x.UpdateAsync(It.IsAny<User>()), Times.Never());
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
    private UpdateUserProfileCommand CreateCommand(Guid userId, string? newFirstName, string? newSecondName)
    {
        return new UpdateUserProfileCommand(userId, newFirstName, newSecondName);
    }
    private UpdateUserProfileCommandHandler CreateHandler()
    {
        return new UpdateUserProfileCommandHandler(_userRepository.Object, _unitOfWork.Object);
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
