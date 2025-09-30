using AutoMapper;
using Million.Api.Application.DTOs;
using Million.Api.Domain.Entities;
using Million.Api.Domain.ValueObjects;

namespace Million.Api.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Property mappings
        CreateMap<Property, PropertyDto>();
        CreateMap<CreatePropertyDto, Property>();
        CreateMap<PropertyFilterDto, PropertyFilter>();

        // Owner mappings
        CreateMap<Owner, OwnerDto>();
        CreateMap<CreateOwnerDto, Owner>();

        // User mappings
        CreateMap<CreateUserRequestDto, User>();
        CreateMap<User, UserDto>();
    }
}