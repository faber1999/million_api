namespace Million.Api.Application.DTOs;

public sealed record UserFilterDto
(
    string? Name = null,
    string? Email = null,
    int Page = 1,
    int PageSize = 10
);