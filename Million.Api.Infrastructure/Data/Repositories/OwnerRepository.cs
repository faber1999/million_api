using Million.Api.Domain.Entities;
using Million.Api.Domain.Repositories;
using Million.Api.Infrastructure.Data.Contexts;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Million.Api.Infrastructure.Data.Repositories;

public class OwnerRepository : IOwnerRepository
{
    private readonly IMongoCollection<Owner> _owners;

    public OwnerRepository(MongoDbContext context)
    {
        _owners = context.Owners;
    }

    public async Task<Owner?> GetByIdAsync(string id)
    {
        if (!ObjectId.TryParse(id, out _))
            return null;

        return await _owners.Find(o => o.Id == id).FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Owner>> GetAllAsync()
    {
        return await _owners.Find(_ => true).ToListAsync();
    }

    public async Task<Owner> CreateAsync(Owner owner)
    {
        await _owners.InsertOneAsync(owner);
        return owner;
    }

    public async Task<Owner?> UpdateAsync(string id, Owner owner)
    {
        if (!ObjectId.TryParse(id, out _))
            return null;

        owner.Id = id;

        var result = await _owners.ReplaceOneAsync(
            o => o.Id == id,
            owner);

        return result.MatchedCount > 0 ? owner : null;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        if (!ObjectId.TryParse(id, out _))
            return false;

        var result = await _owners.DeleteOneAsync(o => o.Id == id);
        return result.DeletedCount > 0;
    }

    public async Task<bool> ExistsAsync(string id)
    {
        if (!ObjectId.TryParse(id, out _))
            return false;

        return await _owners.Find(o => o.Id == id).AnyAsync();
    }
}