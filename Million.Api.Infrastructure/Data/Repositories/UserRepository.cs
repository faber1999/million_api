using Million.Api.Domain.Repositories;
using Million.Api.Infrastructure.Data.Contexts;
using Million.Api.Domain.Entities;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Million.Api.Infrastructure.Data.Repositories;

public class UserRepository : IUserRepository
{
    private readonly IMongoCollection<User> _users;
    public UserRepository(MongoDbContext context)
    {
        _users = context.Users;
    }

    public async Task<User?> GetByIdAsync(string id, CancellationToken ct)
    {
        if (!ObjectId.TryParse(id, out _))
            return null;

        return await _users.Find(o => o.Id == id).FirstOrDefaultAsync(ct);
    }

    public async Task<IEnumerable<User>> GetAllAsync(CancellationToken ct)
    {
        return await _users.Find(_ => true).ToListAsync(ct);
    }

    public async Task<User> CreateAsync(User owner, CancellationToken ct)
    {
        await _users.InsertOneAsync(owner, cancellationToken: ct);
        return owner;
    }

    public async Task<User?> UpdateAsync(string id, User owner, CancellationToken ct)
    {
        if (!ObjectId.TryParse(id, out _))
            return null;

        owner.Id = id;

        var result = await _users.ReplaceOneAsync(
            o => o.Id == id,
            owner, cancellationToken: ct);

        return result.MatchedCount > 0 ? owner : null;
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken ct)
    {
        if (!ObjectId.TryParse(id, out _))
            return false;

        var result = await _users.DeleteOneAsync(o => o.Id == id, cancellationToken: ct);
        return result.DeletedCount > 0;
    }

    public async Task<bool> ExistsAsync(string id, CancellationToken ct)
    {
        if (!ObjectId.TryParse(id, out _))
            return false;

        return await _users.Find(o => o.Id == id).AnyAsync(ct);
    }

    public async Task<bool> ExistsByEmailAsync(string email, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(email))
            return false;

        return await _users.Find(o => o.Email == email).AnyAsync(ct);
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(email))
            return null;

        return await _users.Find(u => u.Email == email).FirstOrDefaultAsync(ct);
    }
}