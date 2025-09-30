using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Million.Api.Domain.Entities;

public class RefreshToken
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = ObjectId.GenerateNewId().ToString();

    [BsonElement("token")]
    [BsonRequired]
    public string Token { get; set; } = string.Empty;

    [BsonElement("userId")]
    [BsonRepresentation(BsonType.ObjectId)]  // Si User.Id también es ObjectId
    public string UserId { get; set; } = string.Empty;

    [BsonElement("createdAt")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [BsonElement("expiresAt")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime ExpiresAt { get; set; }

    [BsonElement("revokedAt")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime? RevokedAt { get; set; }

    [BsonElement("isRevoked")]
    public bool IsRevoked { get; set; } = false;

    [BsonElement("isUsed")]
    public bool IsUsed { get; set; } = false;

    [BsonElement("deviceInfo")]
    [BsonIgnoreIfNull]
    public string? DeviceInfo { get; set; }

    [BsonElement("ipAddress")]
    [BsonIgnoreIfNull]
    public string? IpAddress { get; set; }

    [BsonElement("replacedByToken")]
    [BsonIgnoreIfNull]
    public string? ReplacedByToken { get; set; }

    // NO usar navigation property en MongoDB
    [BsonIgnore]
    public User? User { get; set; }

    // Computed property - no se guarda en BD
    [BsonIgnore]
    public bool IsActive => !IsRevoked && !IsUsed && ExpiresAt > DateTime.UtcNow;

    // Constructor para facilitar creación
    public RefreshToken() { }

    public RefreshToken(string userId, string token, int expirationDays = 7)
    {
        UserId = userId;
        Token = token;
        CreatedAt = DateTime.UtcNow;
        ExpiresAt = DateTime.UtcNow.AddDays(expirationDays);
    }
}