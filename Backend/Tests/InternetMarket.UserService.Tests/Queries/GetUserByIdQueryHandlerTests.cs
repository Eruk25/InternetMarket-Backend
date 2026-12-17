using System;
using InternetMarket.UserService.Application.Abstractions.Repositories;
using InternetMarket.UserService.Application.Users.Get;
using InternetMarket.UserService.Domain.Entities;
using InternetMarket.UserService.Domain.ValueObjects;
using MassTransit.Middleware;
using Moq;

namespace InternetMarket.UserService.Tests.Queries;

public class GetUserByIdQueryHandlerTests
{
    private readonly Mock<IUserRepository> _userRepository = new();
    [Fact]
    public async Task Handle_ShouldGetUser_WhenIdIsExistsAsync()
    {
        var user = CreateUser();
        var query = CreateQuery(user.Id);

        _userRepository
            .Setup(x => x.GetByIdAsync(query.Id))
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
    public async Task Handle_ShouldThrow_WhenUserIdDoesNotExistAsync()
    {
        var query = CreateQuery(Guid.NewGuid());

        _userRepository
            .Setup(x => x.GetByIdAsync(query.Id))
            .ReturnsAsync((User?)null);

        var handler = CreateHandler();
        await Assert.ThrowsAsync<KeyNotFoundException>(() => handler.Handle(query, CancellationToken.None));
    }
    private GetUserByIdQueryHandler CreateHandler()
    {
        return new GetUserByIdQueryHandler(_userRepository.Object);
    }
    private GetUserByIdQuery CreateQuery(Guid userId)
    {
        return new GetUserByIdQuery(userId);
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
