namespace Million.Api.Application.DTOs;

public sealed record LoginRequestDto
(
    string Email,
    string Password
);
