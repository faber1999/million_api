using Million.Api.Domain.Entities;
using MongoDB.Driver;

namespace Million.Api.Infrastructure.Data.Contexts;

public class MongoDbContext
{
    private readonly IMongoDatabase _database;

    public MongoDbContext(IMongoClient mongoClient, string databaseName)
    {
        _database = mongoClient.GetDatabase(databaseName);
    }

    public IMongoCollection<Property> Properties =>
        _database.GetCollection<Property>("Properties");

    public IMongoCollection<Owner> Owners =>
        _database.GetCollection<Owner>("Owners");

    public IMongoCollection<User> Users =>
        _database.GetCollection<User>("Users");

    public IMongoCollection<RefreshToken> RefreshTokens =>
        _database.GetCollection<RefreshToken>("RefreshTokens");
}