using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Million.Api.Domain.Entities;

public class User : Person
{
    [BsonElement("password")]
    public required string Password { get; set; }
}
