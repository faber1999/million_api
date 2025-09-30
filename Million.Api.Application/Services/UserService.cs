using AutoMapper;
using Million.Api.Application.DTOs;
using Million.Api.Application.Interfaces;
using Million.Api.Domain.Abstractions;
using Million.Api.Domain.Entities;
using Million.Api.Domain.Errors.User;
using Million.Api.Domain.Repositories;
using Million.Api.Infrastructure.Interfaces;

namespace Million.Api.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;
    private readonly IPasswordHasher _passwordHasher;

    public UserService(IUserRepository userRepository, IMapper mapper, IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _mapper = mapper;
        _passwordHasher = passwordHasher;
    }

    public async Task<Result<CreateUserResponseDto>> CreateAsync(CreateUserRequestDto createUserRequestDto, CancellationToken ct)
    {
        var exists = await _userRepository.ExistsByEmailAsync(createUserRequestDto.Email, ct);

        if (exists)
            return Result.Failure<CreateUserResponseDto>(UserErrors.UserAlreadyExists);

        var newUser = _mapper.Map<User>(createUserRequestDto);

        newUser.Password = await _passwordHasher.HashPasswordAsync(createUserRequestDto.Password);

        var result = await _userRepository.CreateAsync(newUser, ct);

        if (result.Id is null)
            return Result.Failure<CreateUserResponseDto>(UserErrors.NotCreated);

        return new CreateUserResponseDto(result.Id, "User created successfully");
    }

    public async Task<Result<PagedResultDto<UserDto>>> GetAllAsync(UserFilterDto filterDto, CancellationToken ct)
    {
        var users = await _userRepository.GetAllAsync(ct);
        
        // Aplicar filtros
        if (!string.IsNullOrEmpty(filterDto.Name))
        {
            users = users.Where(u => u.Name.Contains(filterDto.Name, StringComparison.OrdinalIgnoreCase));
        }
        
        if (!string.IsNullOrEmpty(filterDto.Email))
        {
            users = users.Where(u => u.Email.Contains(filterDto.Email, StringComparison.OrdinalIgnoreCase));
        }

        var totalCount = users.Count();
        
        // Aplicar paginación
        var pagedUsers = users
            .Skip((filterDto.Page - 1) * filterDto.PageSize)
            .Take(filterDto.PageSize)
            .ToList();

        var userDtos = _mapper.Map<List<UserDto>>(pagedUsers);

        var result = PagedResultDto<UserDto>.Create(userDtos, totalCount, filterDto.Page, filterDto.PageSize);
        
        return Result.Success(result);
    }

    public async Task<Result<UserDto>> GetByIdAsync(string id, CancellationToken ct)
    {
        var user = await _userRepository.GetByIdAsync(id, ct);
        
        if (user == null)
            return Result.Failure<UserDto>(UserErrors.NotFound);

        var userDto = _mapper.Map<UserDto>(user);
        return Result.Success(userDto);
    }

    public async Task<Result<UserDto>> UpdateAsync(string id, UpdateUserDto updateDto, CancellationToken ct)
    {
        var existingUser = await _userRepository.GetByIdAsync(id, ct);
        
        if (existingUser == null)
            return Result.Failure<UserDto>(UserErrors.NotFound);

        // Verificar si el email ya existe (solo si se está actualizando)
        if (!string.IsNullOrEmpty(updateDto.Email) && updateDto.Email != existingUser.Email)
        {
            var emailExists = await _userRepository.ExistsByEmailAsync(updateDto.Email, ct);
            if (emailExists)
                return Result.Failure<UserDto>(UserErrors.EmailAlreadyExists);
        }

        // Actualizar solo las propiedades especificadas
        var updatedUser = new User
        {
            Id = existingUser.Id,
            Name = updateDto.Name ?? existingUser.Name,
            Address = updateDto.Address ?? existingUser.Address,
            Email = updateDto.Email ?? existingUser.Email,
            Phone = updateDto.Phone ?? existingUser.Phone,
            Birthday = updateDto.Birthday ?? existingUser.Birthday,
            CreatedAt = existingUser.CreatedAt,
            Password = existingUser.Password // Mantener la contraseña existente
        };

        var result = await _userRepository.UpdateAsync(id, updatedUser, ct);
        
        if (result == null)
            return Result.Failure<UserDto>(UserErrors.UpdateFailed);

        var userDto = _mapper.Map<UserDto>(result);
        return Result.Success(userDto);
    }

    public async Task<Result<bool>> DeleteAsync(string id, CancellationToken ct)
    {
        var exists = await _userRepository.ExistsAsync(id, ct);
        
        if (!exists)
            return Result.Failure<bool>(UserErrors.NotFound);

        var deleted = await _userRepository.DeleteAsync(id, ct);
        
        if (!deleted)
            return Result.Failure<bool>(UserErrors.DeleteFailed);

        return Result.Success(true);
    }
}