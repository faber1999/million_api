namespace Million.Api.Application.DTOs;

public sealed record UpdateUserDto
(
    string? Name = null,
    string? Address = null,
    string? Email = null,
    string? Phone = null,
    DateTime? Birthday = null
);