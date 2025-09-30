using Million.Api.Domain.Entities;

namespace Million.Api.Domain.Repositories;

public interface IOwnerRepository
{
    Task<Owner?> GetByIdAsync(string id);
    Task<IEnumerable<Owner>> GetAllAsync();
    Task<Owner> CreateAsync(Owner owner);
    Task<Owner?> UpdateAsync(string id, Owner owner);
    Task<bool> DeleteAsync(string id);
    Task<bool> ExistsAsync(string id);
}