namespace Million.Api.Application.DTOs;

public sealed record UserDto
(
    string Id,
    string Name,
    string Address,
    string Email,
    string Phone,
    DateTime Birthday,
    DateTime CreatedAt
);