using Million.Api.Application.DTOs;
using Million.Api.Domain.Entities;

namespace Million.Api.Tests.Helpers;

public static class TestDataBuilder
{
    public static CreateUserRequestDto CreateValidUserRequest()
    {
        return new CreateUserRequestDto
        {
            Name = "John Doe",
            Email = "john.doe@example.com",
            Password = "SecurePassword123!",
            Phone = "+1234567890",
            Address = "123 Main Street, City, Country",
            Birthday = new DateTime(1990, 5, 15)
        };
    }

    public static User CreateValidUser(string id = "test-user-id")
    {
        return new User
        {
            Id = id,
            Name = "John Doe",
            Email = "john.doe@example.com",
            Password = "hashedPassword",
            Phone = "+1234567890",
            Address = "123 Main Street, City, Country",
            Birthday = new DateTime(1990, 5, 15),
            CreatedAt = DateTime.UtcNow
        };
    }

    public static CreateOwnerDto CreateValidOwnerRequest()
    {
        return new CreateOwnerDto(
            Name: "Jane Smith",
            Address: "456 Oak Avenue, City, Country",
            Phone: "+0987654321",
            Birthday: new DateTime(1985, 8, 20)
        );
    }

    public static Owner CreateValidOwner(string id = "test-owner-id")
    {
        return new Owner
        {
            Id = id,
            Name = "Jane Smith",
            Address = "456 Oak Avenue, City, Country",
            Phone = "+0987654321",
            Birthday = new DateTime(1985, 8, 20),
            CreatedAt = DateTime.UtcNow
        };
    }

    public static CreatePropertyDto CreateValidPropertyRequest(string ownerId = "test-owner-id")
    {
        return new CreatePropertyDto(
            IdOwner: ownerId,
            Name: "Beautiful House",
            Address: "789 Pine Street, City, Country",
            Price: 250000.00m,
            CodeInternal: 12345,
            Year: 2020,
            Image: "https://example.com/house.jpg"
        );
    }

    public static Property CreateValidProperty(string id = "test-property-id", string ownerId = "test-owner-id")
    {
        return new Property
        {
            Id = id,
            IdOwner = ownerId,
            Name = "Beautiful House",
            Address = "789 Pine Street, City, Country",
            Price = 250000.00m,
            CodeInternal = 12345,
            Year = 2020,
            Image = "https://example.com/house.jpg",
            CreatedAt = DateTime.UtcNow
        };
    }

    public static RefreshToken CreateValidRefreshToken(string userId = "test-user-id")
    {
        return new RefreshToken
        {
            Id = "test-refresh-token-id",
            Token = "sample-refresh-token",
            UserId = userId,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            DeviceInfo = "Test Device",
            IpAddress = "127.0.0.1"
        };
    }

    public static UpdateUserDto CreateValidUpdateUserRequest()
    {
        return new UpdateUserDto
        {
            Name = "John Updated",
            Email = "john.updated@example.com",
            Phone = "+1111111111",
            Address = "Updated Address",
            Birthday = new DateTime(1991, 6, 16)
        };
    }

    public static UserFilterDto CreateUserFilter()
    {
        return new UserFilterDto
        {
            Name = "John",
            Email = "john",
            Page = 1,
            PageSize = 10
        };
    }

    public static PropertyFilterDto CreatePropertyFilter()
    {
        return new PropertyFilterDto(
            Name: "House",
            Address: "Street",
            MinPrice: 100000,
            MaxPrice: 500000,
            Page: 1,
            PageSize: 10
        );
    }
}