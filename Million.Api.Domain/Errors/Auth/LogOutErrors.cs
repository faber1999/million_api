using Million.Api.Domain.Abstractions;

namespace Million.Api.Domain.Errors.Auth;

public static class LogOutErrors
{
    public static Error NonExistentToken = new(
    "LogOut.NonExistentToken",
    "The token not exists.");

    public static Error InvalidToken = new(
   "LogOut.InvalidToken",
   "The token is invalid.");

    public static Error NoHttpContext = new(
"LogOut.NoHttpContext",
"The token context not exists.");
}
