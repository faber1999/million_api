using AutoMapper;
using FluentAssertions;
using Million.Api.Application.DTOs;
using Million.Api.Application.Interfaces;
using Million.Api.Application.Services;
using Million.Api.Domain.Repositories;
using Million.Api.Tests.Helpers;
using Million.Api.Domain.Entities;
using Million.Api.Domain.Errors.User;
using Million.Api.Infrastructure.Interfaces;
using Moq;
using NUnit.Framework;

namespace Million.Api.Tests.Application.Services;

[TestFixture]
public class UserServiceTests
{
    private Mock<IUserRepository> _userRepositoryMock;
    private Mock<IMapper> _mapperMock;
    private Mock<IPasswordHasher> _passwordHasherMock;
    private IUserService _userService;

    [SetUp]
    public void SetUp()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _mapperMock = new Mock<IMapper>();
        _passwordHasherMock = new Mock<IPasswordHasher>();
        
        _userService = new UserService(
            _userRepositoryMock.Object,
            _mapperMock.Object,
            _passwordHasherMock.Object
        );
    }

    [Test]
    public async Task CreateAsync_WithValidData_ShouldReturnSuccessResult()
    {
        // Arrange
        var createUserDto = TestDataBuilder.CreateValidUserRequest();
        var user = TestDataBuilder.CreateValidUser();
        var createdUser = TestDataBuilder.CreateValidUser("created-id");
        
        _userRepositoryMock
            .Setup(x => x.ExistsByEmailAsync(createUserDto.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _mapperMock
            .Setup(x => x.Map<User>(createUserDto))
            .Returns(user);

        _passwordHasherMock
            .Setup(x => x.HashPasswordAsync(createUserDto.Password, It.IsAny<CancellationToken>()))
            .ReturnsAsync("hashed-password");

        _userRepositoryMock
            .Setup(x => x.CreateAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(createdUser);

        // Act
        var result = await _userService.CreateAsync(createUserDto, CancellationToken.None);

        // Assert
        result.ShouldBeSuccessful();
        result.Value.Id.Should().Be("created-id");
    }

    [Test]
    public async Task CreateAsync_WithExistingEmail_ShouldReturnFailureResult()
    {
        // Arrange
        var createUserDto = TestDataBuilder.CreateValidUserRequest();
        
        _userRepositoryMock
            .Setup(x => x.ExistsByEmailAsync(createUserDto.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _userService.CreateAsync(createUserDto, CancellationToken.None);

        // Assert
        result.ShouldBeFailure();
        result.Error.Should().Be(UserErrors.UserAlreadyExists);
    }

    [Test]
    public async Task GetByIdAsync_WithExistingId_ShouldReturnUser()
    {
        // Arrange
        var userId = "test-id";
        var user = TestDataBuilder.CreateValidUser(userId);
        var userDto = new UserDto(userId, "name", "address", "email", "phone", DateTime.Now, DateTime.Now);
        
        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _mapperMock
            .Setup(x => x.Map<UserDto>(user))
            .Returns(userDto);

        // Act
        var result = await _userService.GetByIdAsync(userId, CancellationToken.None);

        // Assert
        result.ShouldBeSuccessful();
        result.Value.Id.Should().Be(userId);
    }

    [Test]
    public async Task GetByIdAsync_WithNonExistingId_ShouldReturnFailure()
    {
        // Arrange
        var userId = "non-existing-id";
        
        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _userService.GetByIdAsync(userId, CancellationToken.None);

        // Assert
        result.ShouldBeFailure();
        result.Error.Should().Be(UserErrors.NotFound);
    }

    [Test]
    public async Task DeleteAsync_WithExistingUser_ShouldReturnSuccess()
    {
        // Arrange
        var userId = "test-id";
        
        _userRepositoryMock
            .Setup(x => x.ExistsAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _userRepositoryMock
            .Setup(x => x.DeleteAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _userService.DeleteAsync(userId, CancellationToken.None);

        // Assert
        result.ShouldBeSuccessful();
        result.Value.Should().BeTrue();
    }
}