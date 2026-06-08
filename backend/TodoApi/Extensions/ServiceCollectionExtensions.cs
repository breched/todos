using System.Security.Claims;
using System.Text;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TodoApi.Data;
using TodoApi.Helpers;
using TodoApi.Models.Auth;
using TodoApi.Models.Tasks;
using TodoApi.Services;
using TodoApi.Validators;
using TodoApi.Validators.Requests;

namespace TodoApi.Extensions;

public static class ServiceCollectionExtensions
{
    public const string CorsPolicy = "frontend";

    public static IServiceCollection AddTodoPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(configuration.GetConnectionString("DefaultConnection")));

        return services;
    }

    public static IServiceCollection AddTodoApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));

        services.AddSingleton<IPasswordHasher, IdentityPasswordHasher>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ITaskService, TaskService>();


        services.AddScoped<IValidator<RegisterRequest>, RegisterRequestValidator>();
        services.AddScoped<IValidator<LoginRequest>, LoginRequestValidator>();
        services.AddScoped<IValidator<CreateTaskRequest>, CreateTaskRequestValidator>();
        services.AddScoped<IValidator<UpdateTaskRequest>, UpdateTaskRequestValidator>();

        services.AddScoped(typeof(RequestValidationFilter<>));

        return services;
    }

    public static IServiceCollection AddTodoAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var jwtOptions = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>();
        if (jwtOptions is null || string.IsNullOrEmpty(jwtOptions.Secret))
            throw new InvalidOperationException("JWT secret is not configured (Jwt:Secret).");

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Secret)),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ClockSkew = TimeSpan.Zero,
                    NameClaimType = ClaimTypes.NameIdentifier
                };
            });

        services.AddAuthorization();

        return services;
    }

    public static IServiceCollection AddTodoCors(this IServiceCollection services, IConfiguration configuration)
    {
        var allowedOrigins = configuration
            .GetSection("Cors:AllowedOrigins")
            .Get<string[]>() ?? new[] { "http://localhost:5173", "http://localhost:4200" };

        services.AddCors(options =>
        {
            options.AddPolicy(CorsPolicy, policy =>
            {
                policy.WithOrigins(allowedOrigins)
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            });
        });

        return services;
    }

    public static IServiceCollection AddTodoControllers(this IServiceCollection services)
    {

        services.AddControllers();

        services.Configure<ApiBehaviorOptions>(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                var errors = new List<string>();

                foreach (var (key, entry) in context.ModelState)
                {
                    if (entry.Errors.Count == 0 || string.IsNullOrEmpty(key))
                        continue;

                    foreach (var error in entry.Errors)
                    {
                        if (error.ErrorMessage.Contains("field is required", StringComparison.OrdinalIgnoreCase))
                            continue;

                        var field = key.Contains('.') ? key[(key.LastIndexOf('.') + 1)..] : key;
                        errors.Add($"'{field}' has an invalid value.");
                    }
                }

                if (errors.Count == 0)
                    errors.Add("The request body is invalid.");

                return new BadRequestObjectResult(new ErrorResult(errors.Distinct()));
            };
        });

        return services;
    }

    public static IServiceCollection AddTodoOpenApi(this IServiceCollection services)
    {
        services.AddOpenApi("v1", options =>
        {
            options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
        });

        return services;
    }
}
