using AutoMapper;
using Million.Api.Application.DTOs;
using Million.Api.Application.Interfaces;
using Million.Api.Domain.Abstractions;
using Million.Api.Domain.Errors.Auth;
using Million.Api.Domain.Repositories;
using Million.Api.Infrastructure.Interfaces;

namespace Million.Api.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IMapper _mapper;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuthService(
        IUserRepository userRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IMapper mapper,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        IHttpContextAccessor httpContextAccessor)
    {
        _userRepository = userRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _mapper = mapper;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<Result<LoginResponseDto>> LoginAsync(LoginRequestDto loginRequestDto, CancellationToken ct = default)
    {
        if (!IsValidEmail(loginRequestDto.Email))
            return Result.Failure<LoginResponseDto>(AuthErrors.InvalidEmail);

        var user = await _userRepository.GetByEmailAsync(loginRequestDto.Email, ct);

        if (user is null)
            return Result.Failure<LoginResponseDto>(AuthErrors.NotFound);

        var passwordValidation = await _passwordHasher.VerifyPasswordAsync(loginRequestDto.Password, user.Password, ct);

        if (!passwordValidation)
            return Result.Failure<LoginResponseDto>(AuthErrors.UserOrPasswordIncorrect);

        var accessToken = await _tokenService.GenerateAccessTokenAsync(user, ct);
        var refreshToken = await _tokenService.GenerateRefreshTokenAsync(user, ct);

        SetLoginCookies(accessToken, refreshToken);

        var authResponse = new LoginResponseDto
        (
            user.Id,
            user.Email,
            user.Name
        );

        return authResponse;
    }

    private void SetLoginCookies(string accessToken, string refreshToken)
    {
        /* Configurar cookie para Access Token */
        _httpContextAccessor.HttpContext!.Response.Cookies.Append("AccessToken", accessToken, new CookieOptions
        {
            HttpOnly = true,        /* No accesible via JavaScript */
            Secure = true,          /* Solo HTTPS */
            SameSite = SameSiteMode.None,  /* Protección CSRF */
            Expires = DateTimeOffset.UtcNow.AddMinutes(2)  /* Corta duración */
        });

        /* Configurar cookie para Refresh Token */
        _httpContextAccessor.HttpContext!.Response.Cookies.Append("RefreshToken", refreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.None,
            Expires = DateTimeOffset.UtcNow.AddDays(7)
        });
    }

    public async Task<Result<LogoutResponseDto>> LogoutAsync(CancellationToken cancellationToken = default)
    {
        if (_httpContextAccessor.HttpContext is null)
            return Result.Failure<LogoutResponseDto>(LogOutErrors.NoHttpContext);

        var token = _httpContextAccessor.HttpContext.Request.Cookies["RefreshToken"];

        if (string.IsNullOrEmpty(token))
            return Result.Failure<LogoutResponseDto>(LogOutErrors.NonExistentToken);


        var revokeResult = await _tokenService.RevokeRefreshTokenAsync(token, cancellationToken);

        if (!revokeResult)
            return Result.Failure<LogoutResponseDto>(LogOutErrors.InvalidToken);

        RemoveCookies();

        var logoutResponse = new LogoutResponseDto(
             "OK",
            "Logout successful"
        );

        return Result.Success(logoutResponse);
    }

    private void RemoveCookies()
    {
        _httpContextAccessor.HttpContext!.Response.Cookies.Delete("AccessToken");
        _httpContextAccessor.HttpContext!.Response.Cookies.Delete("RefreshToken");
    }

    public async Task<Result<RefreshResponseDto>> RefreshTokenAsync(CancellationToken ct = default)
    {
        var token = _httpContextAccessor.HttpContext!.Request.Cookies["RefreshToken"];

        if (string.IsNullOrEmpty(token))
            return Result.Failure<RefreshResponseDto>(RefreshTokenErrors.NonExistentToken);

        var validationResult = await _tokenService.ValidateRefreshTokenAsync(token, ct);

        if (!validationResult.IsValid)
            return Result.Failure<RefreshResponseDto>(RefreshTokenErrors.InvalidRefreshToken);

        if (validationResult.UserId is null)
            return Result.Failure<RefreshResponseDto>(RefreshTokenErrors.TokenCorrupt);

        var user = await _userRepository.GetByIdAsync(validationResult.UserId, ct);

        if (user is null)
            return Result.Failure<RefreshResponseDto>(RefreshTokenErrors.TokenUserNotExists);

        var newAccessToken = await _tokenService.GenerateAccessTokenAsync(user, ct);
        var newRefreshToken = await _tokenService.GenerateRefreshTokenAsync(user, ct);

        SetLoginCookies(newAccessToken, newRefreshToken);

        var refreshResponse = new RefreshResponseDto(
            user.Id,
            user.Email,
            user.Name
        );

        return refreshResponse;
    }

    private bool IsValidEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }
}