using Million.Api.Domain.Abstractions;

namespace Million.Api.Domain.Errors.Auth;

public static class AuthErrors
{
    public static Error NotFound = new(
    "Auth.NotFound",
    "The user was not found.");

    public static Error InvalidEmail = new(
    "Auth.InvalidEmail",
    "The email is invalid.");

    public static Error UserOrPasswordIncorrect = new(
    "Auth.UserOrPasswordIncorrect",
    "User or password incorrect.");
}
