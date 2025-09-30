using Million.Api.Domain.Abstractions;

namespace Million.Api.Domain.Errors.Auth;

public static class RefreshTokenErrors
{
    public static Error NonExistentToken = new(
    "RefreshToken.NonExistentToken",
    "The token not exists.");

    public static Error TokenUserNotExists = new(
   "RefreshToken.TokenUserNotExists",
   "The user token not exists.");

    public static Error InvalidRefreshToken = new(
   "RefreshToken.InvalidRefreshToken",
   "The user token not exists.");

    public static Error TokenCorrupt = new(
  "RefreshToken.UserNotFound",
  "The user token is corrupt.");
}
