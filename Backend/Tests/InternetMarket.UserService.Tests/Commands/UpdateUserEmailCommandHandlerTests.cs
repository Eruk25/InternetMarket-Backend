using InternetMarket.UserService.Application.Abstractions.Repositories;
using InternetMarket.UserService.Application.Abstractions.TokenGenerator;
using InternetMarket.UserService.Application.Abstractions.UnitOfWork;
using InternetMarket.UserService.Application.Users.Update.UpdateUserEmail;
using InternetMarket.UserService.Domain.Entities;
using InternetMarket.UserService.Domain.ValueObjects;
using Moq;

namespace InternetMarket.UserService.Tests.Commands;

public class UpdateUserEmailCommandHandlerTests
{
    private readonly Mock<IUserRepository> _userRepository = new();
    private readonly Mock<IEmailVerificationTokenRepository> _emailVerificationTokenRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<ITokenGenerator> _tokenGenerator = new();

    [Fact]
    public async Task Handle_ShouldUpdateUserEmail_WhenTokenIsValidAsync()
    {
        var user = CreateUser();
        var verificationToken = CreateToken(user.Id, null, "newEmail@gmail.com");
        var command = CreateCommand(user.Id, verificationToken.Id);
        var expectedToken = "new_token";
        _emailVerificationTokenRepository
            .Setup(x => x.GetByIdAsync(command.Token))
            .ReturnsAsync(verificationToken);
        _userRepository
            .Setup(x => x.GetByIdAsync(verificationToken.UserId))
            .ReturnsAsync(user);
        _tokenGenerator
            .Setup(x => x.GenerateToken(user))
            .Returns(expectedToken);
        
        var handler = CreateHandler();
        var resultToken = await handler.Handle(command, CancellationToken.None);
        Assert.Equal(expectedToken, resultToken);
        Assert.Equal("newEmail@gmail.com", user.Email.Value);
        
        _userRepository.Verify(x => x.UpdateAsync(user), Times.Once);
        _unitOfWork.Verify(x => x.SaveChangesAsync(CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrow_WhenTokenIsExpiredAsync()
    {
        var expiredToken = CreateToken(Guid.NewGuid(), DateTime.UtcNow.AddMinutes(-30), "newEmail@gmail.com");
        var command = CreateCommand(expiredToken.UserId, expiredToken.Id);

        _emailVerificationTokenRepository
            .Setup(x => x.GetByIdAsync(command.Token))
            .ReturnsAsync(expiredToken);

        var handler = CreateHandler();
        await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(command, CancellationToken.None));
        
        _userRepository.Verify(x => x.UpdateAsync(It.IsAny<User>()), Times.Never);
        _unitOfWork.Verify(x => x.SaveChangesAsync(CancellationToken.None), Times.Never);
        _tokenGenerator.Verify(x => x.GenerateToken(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldThrow_WhenTokenIsNullAsync()
    {
        var command = CreateCommand(Guid.NewGuid(), Guid.Empty);
        
        _emailVerificationTokenRepository
            .Setup(x => x.GetByIdAsync(command.Token))
            .ReturnsAsync((EmailVerificationToken?)null);
        
        var handler = CreateHandler();
        await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(command, CancellationToken.None));

        _userRepository.Verify(x => x.UpdateAsync(It.IsAny<User>()), Times.Never);
        _unitOfWork.Verify(x => x.SaveChangesAsync(CancellationToken.None), Times.Never);
        _tokenGenerator.Verify(x => x.GenerateToken(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldThrow_WhenUserIsNullAsync()
    {
        var userId = Guid.NewGuid();
        var token = CreateToken(userId, null, "newEmail@gmail.com");
        var command = CreateCommand(userId, token.Id);
        _emailVerificationTokenRepository
            .Setup(x => x.GetByIdAsync(command.Token))
            .ReturnsAsync(token);
        _userRepository
            .Setup(x => x.GetByIdAsync(token.UserId))
            .ReturnsAsync((User?)null);
        
        var handler = CreateHandler();
        await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(command, CancellationToken.None));
        
        _userRepository.Verify(x => x.UpdateAsync(It.IsAny<User>()), Times.Never);
        _unitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        _tokenGenerator.Verify(x => x.GenerateToken(It.IsAny<User>()), Times.Never);
    }

    private UpdateUserEmailCommand CreateCommand(Guid userId, Guid token)
    {
        return new UpdateUserEmailCommand(userId, token);
    }

    private UpdateUserEmailCommandHandler CreateHandler()
    {
        return new UpdateUserEmailCommandHandler(_userRepository.Object, _emailVerificationTokenRepository.Object, _unitOfWork.Object, _tokenGenerator.Object);
    }

    private User CreateUser()
    {
        return new User(
            new FullName("FirstName", "LastName"),
            Email.Create("example@gmail.com"),
            Password.Create("hashed-password")
        );
    }
    
    private EmailVerificationToken CreateToken(Guid userId, DateTime? expiresAt, string newEmail)
    {
        return new EmailVerificationToken()
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = expiresAt ?? DateTime.UtcNow.AddMinutes(30),
            NewEmail = newEmail
        };
    }

}