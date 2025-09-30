using Million.Api.Domain.Abstractions;

namespace Million.Api.Domain.Errors.User;

public static class UserErrors
{
    public static Error NotCreated = new(
        "User.NotCreated",
        "The user was not created.");

    public static Error UserAlreadyExists = new(
        "User.UserAlreadyExists",
        "The user already exists.");

    public static Error NotFound = new(
        "User.NotFound",
        "The user was not found.");

    public static Error EmailAlreadyExists = new(
        "User.EmailAlreadyExists",
        "A user with this email already exists.");

    public static Error UpdateFailed = new(
        "User.UpdateFailed",
        "The user could not be updated.");

    public static Error DeleteFailed = new(
        "User.DeleteFailed",
        "The user could not be deleted.");
}
