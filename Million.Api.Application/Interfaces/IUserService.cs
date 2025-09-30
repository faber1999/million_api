using Million.Api.Application.DTOs;
using Million.Api.Domain.Abstractions;

namespace Million.Api.Application.Interfaces;

public interface IUserService
{
    Task<Result<CreateUserResponseDto>> CreateAsync(CreateUserRequestDto createUserRequestDto, CancellationToken ct);
    Task<Result<PagedResultDto<UserDto>>> GetAllAsync(UserFilterDto filterDto, CancellationToken ct);
    Task<Result<UserDto>> GetByIdAsync(string id, CancellationToken ct);
    Task<Result<UserDto>> UpdateAsync(string id, UpdateUserDto updateDto, CancellationToken ct);
    Task<Result<bool>> DeleteAsync(string id, CancellationToken ct);
}