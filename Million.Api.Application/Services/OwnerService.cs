using AutoMapper;
using Million.Api.Application.DTOs;
using Million.Api.Application.Interfaces;
using Million.Api.Domain.Entities;
using Million.Api.Domain.Repositories;
using Million.Api.Domain.Errors.Owner;
using Million.Api.Domain.Abstractions;

namespace Million.Api.Application.Services;

public class OwnerService : IOwnerService
{
    private readonly IOwnerRepository _ownerRepository;
    private readonly IPropertyRepository _propertyRepository;
    private readonly IMapper _mapper;

    public OwnerService(IOwnerRepository ownerRepository, IPropertyRepository propertyRepository, IMapper mapper)
    {
        _ownerRepository = ownerRepository;
        _propertyRepository = propertyRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<OwnerDto>> GetOwnersAsync()
    {
        var owners = await _ownerRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<OwnerDto>>(owners);
    }

    public async Task<OwnerDto?> GetOwnerByIdAsync(string id)
    {
        var owner = await _ownerRepository.GetByIdAsync(id);
        return owner == null ? null : _mapper.Map<OwnerDto>(owner);
    }

    public async Task<OwnerDto> CreateOwnerAsync(CreateOwnerDto createDto)
    {
        var owner = _mapper.Map<Owner>(createDto);
        var createdOwner = await _ownerRepository.CreateAsync(owner);
        return _mapper.Map<OwnerDto>(createdOwner);
    }

    public async Task<OwnerDto?> UpdateOwnerAsync(string id, UpdateOwnerDto updateDto)
    {
        var existingOwner = await _ownerRepository.GetByIdAsync(id);
        if (existingOwner == null) return null;

        var updatedOwner = new Owner
        {
            Id = existingOwner.Id,
            Name = updateDto.Name ?? existingOwner.Name,
            Address = updateDto.Address ?? existingOwner.Address,
            Phone = updateDto.Phone ?? existingOwner.Phone,
            Birthday = updateDto.Birthday ?? existingOwner.Birthday,
            CreatedAt = existingOwner.CreatedAt
        };

        var result = await _ownerRepository.UpdateAsync(id, updatedOwner);
        return result == null ? null : _mapper.Map<OwnerDto>(result);
    }

    public async Task<Result<bool>> DeleteOwnerAsync(string id)
    {
        // Verificar si el owner existe
        var exists = await _ownerRepository.ExistsAsync(id);
        if (!exists)
            return Result.Failure<bool>(OwnerErrors.NotFound);

        // Verificar si el owner tiene propiedades asignadas
        var hasProperties = await _propertyRepository.HasPropertiesByOwnerIdAsync(id);
        if (hasProperties)
            return Result.Failure<bool>(OwnerErrors.HasAssociatedProperties);

        // Proceder con la eliminación
        var deleted = await _ownerRepository.DeleteAsync(id);
        if (!deleted)
            return Result.Failure<bool>(OwnerErrors.DeleteFailed);

        return Result.Success(true);
    }
}