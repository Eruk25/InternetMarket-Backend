using System;
using System.Reflection.Metadata.Ecma335;
using InternetMarket.UserService.Application.Abstractions.Repositories;
using InternetMarket.UserService.Application.Users.Get;
using InternetMarket.UserService.Domain.Entities;
using InternetMarket.UserService.Domain.ValueObjects;
using MassTransit;
using Moq;

namespace InternetMarket.UserService.Tests.Queries;

public class GetAllUsersQueryHandlerTests
{
    private readonly Mock<IUserRepository> _userRepository = new();

    [Fact]
    public async Task Hadle_ShouldReturnAllUsersAsync()
    {
        var users = new List<User>
        {
            CreateUser(),
            CreateUser()
        };
        var query = CreateQuery();

        _userRepository
            .Setup(x => x.GetAllAsync())
            .ReturnsAsync(users);

        var handler = CreateHandler();
        var result = await handler.Handle(query, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(users.Count, result.Count());

        Assert.Collection(result,
            first =>
            {
                Assert.Equal(users[0].Id, first.Id);
                Assert.Equal(users[0].FullName.FirstName, first.FirstName);
                Assert.Equal(users[0].FullName.LastName, first.LastName);
                Assert.Equal(users[0].Email.Value, first.Email);
                Assert.Equal(users[0].Role.Name, first.Role);
            },
            second =>
            {
                Assert.Equal(users[1].Id, second.Id);
                Assert.Equal(users[1].FullName.FirstName, second.FirstName);
                Assert.Equal(users[1].FullName.LastName, second.LastName);
                Assert.Equal(users[1].Email.Value, second.Email);
                Assert.Equal(users[1].Role.Name, second.Role);
            });
    }

    private GetAllUsersQuery CreateQuery()
    {
        return new GetAllUsersQuery();
    }

    private GetAllUsersQueryHandler CreateHandler()
    {
        return new GetAllUsersQueryHandler(_userRepository.Object);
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
