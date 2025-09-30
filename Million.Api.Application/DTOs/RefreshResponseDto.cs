namespace Million.Api.Application.DTOs;

public sealed record RefreshResponseDto
{
    public string Id { get; init; }
    public string Email { get; init; }
    public string Name { get; init; }

    public RefreshResponseDto(string id, string email, string name)
    {
        if (string.IsNullOrEmpty(id))
            throw new ArgumentException($"{nameof(id)} cannot be null or empty.", nameof(id));

        if (string.IsNullOrEmpty(email))
            throw new ArgumentException($"{nameof(email)} cannot be null or empty.", nameof(email));

        if (string.IsNullOrEmpty(name))
            throw new ArgumentException($"{nameof(name)} cannot be null or empty.", nameof(name));

        Id = id;
        Email = email;
        Name = name;
    }
}
