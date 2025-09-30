using Million.Api.Application.DTOs;

namespace Million.Api.Application.Interfaces;

public interface IPropertyService
{
    Task<PagedResultDto<PropertyDto>> GetPropertiesAsync(PropertyFilterDto filter);
    Task<PropertyDto?> GetPropertyByIdAsync(string id);
    Task<PropertyDto> CreatePropertyAsync(CreatePropertyDto createDto);
    Task<PropertyDto?> UpdatePropertyAsync(string id, UpdatePropertyDto updateDto);
    Task<bool> DeletePropertyAsync(string id);
}