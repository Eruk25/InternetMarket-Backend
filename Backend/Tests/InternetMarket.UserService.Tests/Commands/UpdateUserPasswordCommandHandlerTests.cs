using InternetMarket.UserService.Application.Abstractions.PasswordHasher;
using InternetMarket.UserService.Application.Abstractions.Repositories;
using InternetMarket.UserService.Application.Abstractions.UnitOfWork;
using InternetMarket.UserService.Application.Users.Update.UpdateUserPassword;
using InternetMarket.UserService.Domain.Entities;
using InternetMarket.UserService.Domain.ValueObjects;
using Moq;

namespace InternetMarket.UserService.Tests.Commands;

public class UpdateUserPasswordCommandHandlerTests
{
    private readonly Mock<IUserRepository> _userRepository = new();
    private readonly Mock<IResetPasswordTokenRepository> _resetPasswordTokenRepository = new();
    private readonly Mock<IPasswordHasher> _passwordHasher = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    
    [Fact]
    public async Task Handle_ShouldUpdatePassword_WhenTokenIsValidAsync()
    {
        var user = CreateUser();
        var command = CreateCommand(user.Email.Value);
        var token = CreateToken(Guid.Parse(command.ResetCode), null, user.Id);
        var newPasswordHash = "new-hashed-password";
        _resetPasswordTokenRepository
            .Setup(x => x.GetByIdAsync(Guid.Parse(command.ResetCode)))
            .ReturnsAsync(token);
        _userRepository
            .Setup(x => x.GetByEmailAsync(Email.Create(command.Email)))
            .ReturnsAsync(user);
        _passwordHasher
            .Setup(x => x.HashPassword(command.NewPassword))
            .Returns(newPasswordHash);
        
        var handler = CreateHandler();
        await handler.Handle(command, CancellationToken.None);
        
        Assert.Equal(newPasswordHash, user.Password.Value);
        
        _userRepository.Verify(x => x.UpdateAsync(user), Times.Once);
        _resetPasswordTokenRepository.Verify(x => x.DeleteAsync(token), Times.Once);
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        
    }

    [Fact]
    public async Task Handle_ShouldThrow_WhenTokenIsExpiredAsync()
    {
        var user = CreateUser();
        var command = CreateCommand(user.Email.Value);
        var token = CreateToken(Guid.Parse(command.ResetCode), DateTime.UtcNow.AddDays(-1), user.Id);

        var handler = CreateHandler();
        await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(command, CancellationToken.None));
        
        _passwordHasher.Verify(x => x.HashPassword(It.IsAny<string>()), Times.Never);
        _userRepository.Verify(x => x.UpdateAsync(It.IsAny<User>()), Times.Never);
        _resetPasswordTokenRepository.Verify(x => x.DeleteAsync(It.IsAny<ResetPasswordToken>()), Times.Never);   
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldThrow_WhenTokenIsNullAsync()
    {
        _resetPasswordTokenRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((ResetPasswordToken?)null);
        
        var handler = CreateHandler();
        await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(CreateCommand("test@test.com"), CancellationToken.None));
        
        _userRepository.Verify(x => x.GetByEmailAsync(It.IsAny<Email>()), Times.Never);
        _passwordHasher.Verify(x => x.HashPassword(It.IsAny<string>()), Times.Never);
        _userRepository.Verify(x => x.UpdateAsync(It.IsAny<User>()), Times.Never);
        _resetPasswordTokenRepository.Verify(x => x.DeleteAsync(It.IsAny<ResetPasswordToken>()), Times.Never);
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldThrow_WhenUserIsNullAsync()
    {
        var command = CreateCommand("example@gmail.com");
        var token = CreateToken(Guid.Parse(command.ResetCode), null, Guid.Empty);
        
        _resetPasswordTokenRepository
            .Setup(x => x.GetByIdAsync(Guid.Parse(command.ResetCode)))
            .ReturnsAsync(token);
        _userRepository
            .Setup(x => x.GetByEmailAsync(Email.Create(command.Email)))
            .ReturnsAsync((User?)null);
        
        var handler = CreateHandler();

        await Assert.ThrowsAsync<KeyNotFoundException>(() => handler.Handle(command, CancellationToken.None));

        _passwordHasher.Verify(x => x.HashPassword(It.IsAny<string>()), Times.Never);
        _userRepository.Verify(x => x.UpdateAsync(It.IsAny<User>()), Times.Never);
        _resetPasswordTokenRepository.Verify(x => x.DeleteAsync(It.IsAny<ResetPasswordToken>()), Times.Never);
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Hanlde_ShouldThrow_WhenTokenDoesNotBelongToUserAsync()
    {
        var user = CreateUser();
        var command = CreateCommand(user.Email.Value);
        var token = CreateToken(Guid.Parse(command.ResetCode), null, Guid.NewGuid());

        _resetPasswordTokenRepository
            .Setup(x => x.GetByIdAsync(Guid.Parse(command.ResetCode)))
            .ReturnsAsync(token);
        _userRepository
            .Setup(x => x.GetByEmailAsync(Email.Create(command.Email)))
            .ReturnsAsync(user);
        
        var handler = CreateHandler();
        
        await Assert.ThrowsAsync<InvalidOperationException>(async () => await handler.Handle(command, CancellationToken.None));
        
        _passwordHasher.Verify(x => x.HashPassword(It.IsAny<string>()), Times.Never);
        _userRepository.Verify(x => x.UpdateAsync(It.IsAny<User>()), Times.Never);
        _resetPasswordTokenRepository.Verify(x => x.DeleteAsync(It.IsAny<ResetPasswordToken>()), Times.Never);
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
    
    private UpdateUserPasswordCommandHandler CreateHandler()
    {
        return new UpdateUserPasswordCommandHandler(_userRepository.Object, _resetPasswordTokenRepository.Object, _passwordHasher.Object, _unitOfWork.Object);
    }
    
    private UpdateUserPasswordCommand CreateCommand(string email)
    {
        return new UpdateUserPasswordCommand(email, Guid.NewGuid().ToString(), "newPassword");
    }

    private ResetPasswordToken CreateToken(Guid resetCode, DateTime? expiresAt, Guid userId)
    {
        return new ResetPasswordToken
        {
            Id = resetCode,
            UserId = userId,
            ExpiresAt = expiresAt ?? DateTime.UtcNow.AddMinutes(30)
        };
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