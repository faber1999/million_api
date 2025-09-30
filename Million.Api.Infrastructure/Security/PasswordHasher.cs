using Million.Api.Infrastructure.Interfaces;

namespace Million.Api.Infrastructure.Security;

public class PasswordHasher : IPasswordHasher
{
    public async Task<string> HashPasswordAsync(string password, CancellationToken ct = default)
    {
        return await Task.Run(() => BCrypt.Net.BCrypt.HashPassword(password, 12), ct);
    }

    public async Task<bool> VerifyPasswordAsync(string password, string hash, CancellationToken ct = default)
    {
        return await Task.Run(() => BCrypt.Net.BCrypt.Verify(password, hash), ct);
    }
}