using System;
using InternetMarket.UserService.Application.Abstractions.Repositories;
using InternetMarket.UserService.Application.Users.GetMe;
using InternetMarket.UserService.Domain.Entities;
using InternetMarket.UserService.Domain.ValueObjects;
using Moq;

namespace InternetMarket.UserService.Tests.Queries;

public class GetMyProfileQueryHandlerTests
{
    private readonly Mock<IUserRepository> _userRepository = new();

    [Fact]
    public async Task Handle_ShouldReturnProfile_WhenUserIdExistsAsync()
    {
        var user = CreateUser();
        var query = CreateQuery(user.Id);

        _userRepository
            .Setup(x => x.GetByIdAsync(query.UserId))
            .ReturnsAsync(user);

        var handler = CreateHandler();
        var result = await handler.Handle(query, CancellationToken.None);

        Assert.Multiple(
            () => Assert.Equal(user.Id, result.Id),
            () => Assert.Equal(user.FullName.FirstName, result.FirstName),
            () => Assert.Equal(user.FullName.LastName, result.LastName),
            () => Assert.Equal(user.Email.Value, result.Email),
            () => Assert.Equal(user.Role.Name, result.Role)
        );
    }

    [Fact]
    public async Task Handle_ShouldThrow_WhenUserIdDoesNotExistsAsync()
    {
        var query = CreateQuery(Guid.NewGuid());

        _userRepository
            .Setup(x => x.GetByIdAsync(query.UserId))
            .ReturnsAsync((User?)null);

        var handler = CreateHandler();

        await Assert.ThrowsAsync<KeyNotFoundException>(() => handler.Handle(query, CancellationToken.None));
    }

    private GetMyProfileQuery CreateQuery(Guid userId)
    {
        return new GetMyProfileQuery(userId);
    }

    private GetMyProfileQueryHandler CreateHandler()
    {
        return new GetMyProfileQueryHandler(_userRepository.Object);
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
