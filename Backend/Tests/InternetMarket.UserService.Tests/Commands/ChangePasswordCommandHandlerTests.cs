using InternetMarket.UserService.Application.Abstractions.PasswordHasher;
using InternetMarket.UserService.Application.Abstractions.Repositories;
using InternetMarket.UserService.Application.Abstractions.UnitOfWork;
using InternetMarket.UserService.Application.Users.Update.ChangePassword;
using InternetMarket.UserService.Domain.Entities;
using InternetMarket.UserService.Domain.ValueObjects;
using Moq;

namespace InternetMarket.UserService.Tests.Commands;

public class ChangePasswordCommandHandlerTests
{
    private readonly Mock<IUserRepository> _userRepository = new();
    private readonly Mock<IPasswordHasher> _passwordHasher = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    
    [Fact]
    public async Task Handle_ShouldChangePasswordAsync()
    {
        var user = CreateUser();
        var command = CreateCommand(user.Id);
        var expectedHash = "hashed_new_password"; 
        
        _userRepository
            .Setup(x => x.GetByIdAsync(command.UserId))
            .ReturnsAsync(user);
        _passwordHasher
            .Setup(x => x.VerifyPassword(command.OldPassword, user.Password.Value))
            .Returns(true);
        _passwordHasher
            .Setup(x => x.HashPassword(command.NewPassword))
            .Returns(expectedHash);
        
        var handler = CreateHandler();

        await handler.Handle(command, CancellationToken.None);
        
        Assert.Equal(expectedHash, user.Password.Value);
        
        _userRepository.Verify(x => x.UpdateAsync(user), Times.Once);
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrow_WhenProvideIncorrectOldPasswordAsync()
    {
        var user = CreateUser();
        var command = CreateCommand(user.Id);
        
        _userRepository
            .Setup(x => x.GetByIdAsync(user.Id))
            .ReturnsAsync(user);
        _passwordHasher
            .Setup(x => x.VerifyPassword(command.OldPassword, user.Password.Value))
            .Returns(false);
        
        var handler = CreateHandler();
        
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => handler.Handle(command, CancellationToken.None));
        
        _passwordHasher.Verify(x => x.HashPassword(It.IsAny<string>()), Times.Never);
        _userRepository.Verify(x => x.UpdateAsync(It.IsAny<User>()), Times.Never);
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    private ChangePasswordCommandHandler CreateHandler()
    {
        return new ChangePasswordCommandHandler(_userRepository.Object, _passwordHasher.Object, _unitOfWork.Object);
    }

    private ChangePasswordCommand CreateCommand(Guid userId)
    {
        return new ChangePasswordCommand(userId, "OldPassword", "NewPassword");
    }
    
    private User CreateUser(string hashedPassword = "hashed_old_password")
    {
        return new User(
            new FullName("FirstName", "LastName"),
            Email.Create("example@gmail.com"),
            Password.Create(hashedPassword)
        );
    }
}
    