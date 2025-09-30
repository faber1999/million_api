using AutoMapper;
using Million.Api.Application.DTOs;
using Million.Api.Application.Interfaces;
using Million.Api.Domain.Entities;
using Million.Api.Domain.Repositories;
using Million.Api.Domain.ValueObjects;

namespace Million.Api.Application.Services;

public class PropertyService : IPropertyService
{
    private readonly IPropertyRepository _propertyRepository;
    private readonly IOwnerRepository _ownerRepository;
    private readonly IMapper _mapper;

    public PropertyService(
        IPropertyRepository propertyRepository,
        IOwnerRepository ownerRepository,
        IMapper mapper)
    {
        _propertyRepository = propertyRepository;
        _ownerRepository = ownerRepository;
        _mapper = mapper;
    }

    public async Task<PagedResultDto<PropertyDto>> GetPropertiesAsync(PropertyFilterDto filterDto)
    {
        var filter = _mapper.Map<PropertyFilter>(filterDto);
        var (properties, totalCount) = await _propertyRepository.GetFilteredAsync(filter);

        var propertyDtos = new List<PropertyDto>();

        foreach (var property in properties)
        {
            var owner = await _ownerRepository.GetByIdAsync(property.IdOwner);
            var propertyDto = _mapper.Map<PropertyDto>(property);
            propertyDto = propertyDto with { OwnerName = owner?.Name };
            propertyDtos.Add(propertyDto);
        }

        return PagedResultDto<PropertyDto>.Create(propertyDtos, totalCount, filter.Page, filter.PageSize);
    }

    public async Task<PropertyDto?> GetPropertyByIdAsync(string id)
    {
        var property = await _propertyRepository.GetByIdAsync(id);
        if (property == null) return null;

        var owner = await _ownerRepository.GetByIdAsync(property.IdOwner);
        var propertyDto = _mapper.Map<PropertyDto>(property);
        return propertyDto with { OwnerName = owner?.Name };
    }

    public async Task<PropertyDto> CreatePropertyAsync(CreatePropertyDto createDto)
    {
        var property = _mapper.Map<Property>(createDto);
        var createdProperty = await _propertyRepository.CreateAsync(property);

        var owner = await _ownerRepository.GetByIdAsync(createdProperty.IdOwner);
        var propertyDto = _mapper.Map<PropertyDto>(createdProperty);
        return propertyDto with { OwnerName = owner?.Name };
    }

    public async Task<PropertyDto?> UpdatePropertyAsync(string id, UpdatePropertyDto updateDto)
    {
        var existingProperty = await _propertyRepository.GetByIdAsync(id);
        if (existingProperty == null) return null;

        // Actualizar solo las propiedades especificadas en el DTO, manteniendo las demás
        var updatedProperty = new Property
        {
            Id = existingProperty.Id,
            IdOwner = existingProperty.IdOwner,
            Name = updateDto.Name ?? existingProperty.Name,
            Address = updateDto.Address ?? existingProperty.Address,
            Price = updateDto.Price ?? existingProperty.Price,
            Image = updateDto.Image ?? existingProperty.Image,
            CodeInternal = existingProperty.CodeInternal,
            Year = existingProperty.Year,
            CreatedAt = existingProperty.CreatedAt
        };

        var result = await _propertyRepository.UpdateAsync(id, updatedProperty);
        if (result == null) return null;

        var owner = await _ownerRepository.GetByIdAsync(result.IdOwner);
        var propertyDto = _mapper.Map<PropertyDto>(result);
        return propertyDto with { OwnerName = owner?.Name };
    }

    public async Task<bool> DeletePropertyAsync(string id)
    {
        return await _propertyRepository.DeleteAsync(id);
    }
}