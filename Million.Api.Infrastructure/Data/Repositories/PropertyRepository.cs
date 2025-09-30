using Million.Api.Domain.Entities;
using Million.Api.Domain.Repositories;
using Million.Api.Domain.ValueObjects;
using Million.Api.Infrastructure.Data.Contexts;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Million.Api.Infrastructure.Data.Repositories;

public class PropertyRepository : IPropertyRepository
{
    private readonly IMongoCollection<Property> _properties;

    public PropertyRepository(MongoDbContext context)
    {
        _properties = context.Properties;
    }

    public async Task<IEnumerable<Property>> GetAllAsync()
    {
        return await _properties.Find(_ => true).ToListAsync();
    }

    public async Task<Property?> GetByIdAsync(string id)
    {
        if (!ObjectId.TryParse(id, out _))
            return null;

        return await _properties.Find(p => p.Id == id).FirstOrDefaultAsync();
    }

    public async Task<(IEnumerable<Property> Properties, long TotalCount)> GetFilteredAsync(PropertyFilter filter)
    {
        var filterBuilder = Builders<Property>.Filter.Empty;

        if (!string.IsNullOrEmpty(filter.Name))
        {
            filterBuilder &= Builders<Property>.Filter
                .Regex(p => p.Name, new BsonRegularExpression(filter.Name, "i"));
        }

        if (!string.IsNullOrEmpty(filter.Address))
        {
            filterBuilder &= Builders<Property>.Filter
                .Regex(p => p.Address, new BsonRegularExpression(filter.Address, "i"));
        }

        if (filter.MinPrice.HasValue)
        {
            filterBuilder &= Builders<Property>.Filter.Gte(p => p.Price, filter.MinPrice.Value);
        }

        if (filter.MaxPrice.HasValue)
        {
            filterBuilder &= Builders<Property>.Filter.Lte(p => p.Price, filter.MaxPrice.Value);
        }

        var totalCount = await _properties.CountDocumentsAsync(filterBuilder);

        var properties = await _properties
            .Find(filterBuilder)
            .Skip(filter.Skip)
            .Limit(filter.PageSize)
            .ToListAsync();

        return (properties, totalCount);
    }

    public async Task<Property> CreateAsync(Property property)
    {
        await _properties.InsertOneAsync(property);
        return property;
    }

    public async Task<Property?> UpdateAsync(string id, Property property)
    {
        if (!ObjectId.TryParse(id, out _))
            return null;

        property.Id = id;

        var result = await _properties.ReplaceOneAsync(
            p => p.Id == id, property);

        return result.MatchedCount > 0 ? property : null;
    }

    public async Task<bool> DeleteAsync(string id)
    {
        if (!ObjectId.TryParse(id, out _))
            return false;

        var result = await _properties.DeleteOneAsync(p => p.Id == id);
        return result.DeletedCount > 0;
    }

    public async Task<bool> ExistsAsync(string id)
    {
        if (!ObjectId.TryParse(id, out _))
            return false;

        return await _properties.Find(p => p.Id == id).AnyAsync();
    }

    public async Task<bool> HasPropertiesByOwnerIdAsync(string ownerId)
    {
        if (!ObjectId.TryParse(ownerId, out _))
            return false;

        return await _properties.Find(p => p.IdOwner == ownerId).AnyAsync();
    }
}