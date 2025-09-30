using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Million.Api.Application.Interfaces;
using Million.Api.Application.Services;
using Million.Api.Application.Validations;
using Million.Api.Domain.Repositories;
using Million.Api.Infrastructure.Configuration;
using Million.Api.Infrastructure.Data.Configurations;
using Million.Api.Infrastructure.Data.Contexts;
using Million.Api.Infrastructure.Data.Repositories;
using Million.Api.Infrastructure.Interfaces;
using Million.Api.Infrastructure.Security;
using MongoDB.Driver;
using System.Text;

namespace Million.Api.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // MongoDB Configuration
        services.Configure<MongoDbSettings>(
            configuration.GetSection(MongoDbSettings.SectionName));

        services.AddSingleton<IMongoClient>(serviceProvider =>
        {
            var settings = serviceProvider.GetRequiredService<IOptions<MongoDbSettings>>().Value;
            return new MongoClient(settings.ConnectionString);
        });

        services.AddSingleton<MongoDbContext>(serviceProvider =>
        {
            var mongoClient = serviceProvider.GetRequiredService<IMongoClient>();
            var settings = serviceProvider.GetRequiredService<IOptions<MongoDbSettings>>().Value;
            return new MongoDbContext(mongoClient, settings.DatabaseName);
        });

        // Repositories
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();

        services.AddScoped<IPropertyRepository, PropertyRepository>();
        services.AddScoped<IOwnerRepository, OwnerRepository>();
        services.AddScoped<IUserRepository, UserRepository>();

        return services;
    }

    public static IServiceCollection AddApplication(
        this IServiceCollection services
        )
    {
        // AutoMapper
        services.AddAutoMapper(typeof(Million.Api.Application.Mappings.MappingProfile));

        // Application Services
        services.AddScoped<ITokenService, TokenService>();

        services.AddScoped<IPropertyService, PropertyService>();
        services.AddScoped<IOwnerService, OwnerService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();

        return services;
    }


    public static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services,
        IConfiguration configuration
        )
    {
        var jwtSettings = configuration.GetSection("JwtSettings").Get<JwtSettings>();

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
        })
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidAudience = jwtSettings.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtSettings.Secret)),
        ClockSkew = TimeSpan.Zero
    };

    // Si estás usando cookies para almacenar el token
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            // Leer token desde cookie
            var token = context.Request.Cookies["AccessToken"];
            if (!string.IsNullOrEmpty(token))
            {
                context.Token = token;
            }
            return Task.CompletedTask;
        },
        OnAuthenticationFailed = context =>
        {
            if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
            {
                context.Response.Headers.Add("Token-Expired", "true");
            }
            return Task.CompletedTask;
        }
    };
});
        return services;
    }
    public static IServiceCollection AddValidation(
        this IServiceCollection services
        )
    {
        services.AddFluentValidationAutoValidation();
        services.AddFluentValidationClientsideAdapters();

        services.AddValidatorsFromAssemblyContaining<CreateUserValidation>();

        return services;
    }

    public static IServiceCollection AddSecurity(
        this IServiceCollection services
        )
    {
        services.AddSingleton<IPasswordHasher, PasswordHasher>();

        return services;
    }

    public static IServiceCollection AddAppSettingsConfigurations(
        this IServiceCollection services
        , IConfiguration configuration
        )
    {
        services.Configure<JwtSettings>(
    configuration.GetSection(JwtSettings.SectionName)
);

        return services;
    }
}