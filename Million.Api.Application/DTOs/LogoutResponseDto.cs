namespace Million.Api.Application.DTOs;

public sealed record LogoutResponseDto
{
    public string Status { get; set; }
    public string Message { get; set; }

    public LogoutResponseDto(string status, string message)
    {
        Status = status;
        Message = message;
    }
}