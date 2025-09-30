namespace Million.Api.Infrastructure.Interfaces;

public interface IPasswordHasher
{
    Task<string> HashPasswordAsync(string password, CancellationToken ct = default);
    Task<bool> VerifyPasswordAsync(string password, string hash, CancellationToken ct = default);
}
