namespace Million.Api.Application.DTOs;

public record OwnerDto(
    string Id,
    string Name,
    string Address,
    string Phone,
    DateTime Birthday
);

public record CreateOwnerDto(
    string Name,
    string Address,
    string Phone,
    DateTime Birthday
);

public record UpdateOwnerDto(
    string? Name = null,
    string? Address = null,
    string? Phone = null,
    DateTime? Birthday = null
);