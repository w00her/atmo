using Atmo.Api.Data;
using Atmo.Api.Data.Entities;
using Atmo.Api.Models;
using Atmo.Api.Services;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

using System.Text;

var builder = WebApplication.CreateBuilder(args);

/// ✅ LOGGING
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

/// ✅ CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("dev", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

/// ✅ CONTROLLERS
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

/// ✅ SWAGGER + JWT
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Atmo.Api",
        Version = "v1"
    });

    c.AddSecurityDefinition("Bearer",
        new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Enter JWT token"
        });

    c.AddSecurityRequirement(
        new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference =
                        new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                },
                Array.Empty<string>()
            }
        });
});

/// ✅ DATABASE
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("Postgres"));
});

/// ✅ IDENTITY
builder.Services
    .AddIdentityCore<ApplicationUser>(options =>
    {
        options.User.RequireUniqueEmail = true;

        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireNonAlphanumeric = false;
    })
    .AddRoles<ApplicationRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddSignInManager<SignInManager<ApplicationUser>>()
    .AddDefaultTokenProviders();

/// ✅ SENDGRID
builder.Services.Configure<SendGridOptions>(
    builder.Configuration.GetSection("SendGrid"));

builder.Services.AddScoped<IEmailSender,
    SendGridEmailSender>();

/// ✅ JWT OPTIONS
builder.Services.Configure<JwtOptions>(
    builder.Configuration.GetSection("Jwt"));

builder.Services.AddScoped<IJwtTokenService,
    JwtTokenService>();

/// ✅ JWT AUTH
var jwtOptions = builder.Configuration
    .GetSection("Jwt")
    .Get<JwtOptions>()
    ?? throw new Exception("Jwt options missing");

if (string.IsNullOrWhiteSpace(jwtOptions.Secret))
{
    throw new Exception("Jwt Secret missing");
}

var key = new SymmetricSecurityKey(
    Encoding.UTF8.GetBytes(jwtOptions.Secret));

builder.Services
    .AddAuthentication(
        JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer = jwtOptions.Issuer,
                ValidAudience = jwtOptions.Audience,

                IssuerSigningKey = key,

                ClockSkew = TimeSpan.Zero
            };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

/// ✅ MIGRATIONS
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    var logger = scope.ServiceProvider
        .GetRequiredService<ILogger<AppDbContext>>();

    try
    {
        logger.LogInformation(
            "Starting database migration...");

        await db.Database.MigrateAsync();

        logger.LogInformation(
            "Database migration completed.");
    }
    catch (Exception ex)
    {
        logger.LogError(
            ex,
            "Database migration failed!");

        throw;
    }
}

/// ✅ SWAGGER
app.UseSwagger();

app.UseSwaggerUI();

/// ✅ STATIC FILES
app.UseStaticFiles();

/// ✅ CORS
app.UseCors("dev");

/// ✅ AUTH
app.UseAuthentication();

app.UseAuthorization();

/// ✅ CONTROLLERS
app.MapControllers();

/// ✅ ROOT
app.MapGet("/", () => "API WORKS");

/// ✅ TEST EMAIL
app.MapGet("/test-email",
    async (IEmailSender email) =>
    {
        await email.SendAsync(
            "iivansheprut@gmail.com",
            "TEST",
            "<h1>WORKS</h1>");

        return Results.Ok("OK");
    });

/// ✅ SEED ROLES
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider
        .GetRequiredService<
            RoleManager<ApplicationRole>>();

    string[] roles =
    {
        "User",
        "Admin"
    };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            var result =
                await roleManager.CreateAsync(
                    new ApplicationRole
                    {
                        Name = role
                    });

            if (!result.Succeeded)
            {
                throw new Exception(
                    "Role create error: " +
                    string.Join(
                        "; ",
                        result.Errors.Select(
                            e => e.Description)));
            }
        }
    }
}

app.Run();