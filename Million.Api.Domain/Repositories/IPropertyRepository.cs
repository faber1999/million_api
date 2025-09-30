using Million.Api.Domain.Entities;
using Million.Api.Domain.ValueObjects;

namespace Million.Api.Domain.Repositories;

public interface IPropertyRepository
{
    Task<IEnumerable<Property>> GetAllAsync();
    Task<Property?> GetByIdAsync(string id);
    Task<(IEnumerable<Property> Properties, long TotalCount)> GetFilteredAsync(PropertyFilter filter);
    Task<Property> CreateAsync(Property property);
    Task<Property?> UpdateAsync(string id, Property property);
    Task<bool> DeleteAsync(string id);
    Task<bool> ExistsAsync(string id);
    Task<bool> HasPropertiesByOwnerIdAsync(string ownerId);
}