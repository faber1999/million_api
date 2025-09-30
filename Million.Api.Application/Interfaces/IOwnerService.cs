using Million.Api.Application.DTOs;
using Million.Api.Domain.Abstractions;

namespace Million.Api.Application.Interfaces;

public interface IOwnerService
{
    Task<IEnumerable<OwnerDto>> GetOwnersAsync();
    Task<OwnerDto?> GetOwnerByIdAsync(string id);
    Task<OwnerDto> CreateOwnerAsync(CreateOwnerDto createDto);
    Task<OwnerDto?> UpdateOwnerAsync(string id, UpdateOwnerDto updateDto);
    Task<Result<bool>> DeleteOwnerAsync(string id);
}