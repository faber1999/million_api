namespace Million.Api.Application.Model;

public class TokenValidationModelResult
{
    public bool IsValid { get; set; }
    public string? UserId { get; set; }  // string en lugar de Guid
    public string? Email { get; set; }
    public string? ErrorMessage { get; set; }

    public static TokenValidationModelResult Success(string userId, string email)
        => new() { IsValid = true, UserId = userId, Email = email };

    public static TokenValidationModelResult Failure(string errorMessage)
        => new() { IsValid = false, ErrorMessage = errorMessage };
}