using System.Text;
using Atmo.Api.Data;
using Atmo.Api.Data.Entities;
using Atmo.Api.Models;
using Atmo.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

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

/// ✅ SWAGGER
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Atmo.Api",
        Version = "v1"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter JWT token"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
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

/// ✅ SERVICES
builder.Services.Configure<SendGridOptions>(
    builder.Configuration.GetSection("SendGrid"));

builder.Services.AddScoped<IEmailSender, SendGridEmailSender>();

builder.Services.Configure<JwtOptions>(
    builder.Configuration.GetSection("Jwt"));

builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();

/// ✅ JWT
var jwtOptions =
    builder.Configuration
        .GetSection("Jwt")
        .Get<JwtOptions>()
    ?? throw new Exception("Jwt configuration missing");

if (string.IsNullOrWhiteSpace(jwtOptions.Secret))
{
    throw new Exception("Jwt secret missing");
}

var signingKey = new SymmetricSecurityKey(
    Encoding.UTF8.GetBytes(jwtOptions.Secret));

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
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

                IssuerSigningKey = signingKey,

                ClockSkew = TimeSpan.Zero
            };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

/// ✅ AUTO MIGRATIONS
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var db = services.GetRequiredService<AppDbContext>();

    var logger =
        services.GetRequiredService<ILogger<Program>>();

    try
    {
        logger.LogInformation("Applying migrations...");

        await db.Database.MigrateAsync();

        logger.LogInformation("Migrations applied.");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Migration error");
        throw;
    }
}

/// ✅ SEED ROLES
using (var scope = app.Services.CreateScope())
{
    var roleManager =
        scope.ServiceProvider
            .GetRequiredService<RoleManager<ApplicationRole>>();

    string[] roles =
    {
        "User",
        "Admin"
    };

    foreach (var role in roles)
    {
        var exists =
            await roleManager.RoleExistsAsync(role);

        if (exists)
            continue;

        var result =
            await roleManager.CreateAsync(
                new ApplicationRole
                {
                    Name = role
                });

        if (!result.Succeeded)
        {
            throw new Exception(
                $"Failed to create role {role}: " +
                string.Join(
                    ", ",
                    result.Errors.Select(x => x.Description)));
        }
    }
}

/// ✅ SWAGGER
app.UseSwagger();
app.UseSwaggerUI();

/// ✅ MIDDLEWARE
app.UseCors("dev");

app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

/// ✅ ROUTES
app.MapControllers();

app.MapGet("/", () => "API WORKS");

/// ✅ TEST EMAIL
app.MapGet("/test-email",
    async (IEmailSender emailSender) =>
    {
        await emailSender.SendAsync(
            "iivansheprut@gmail.com",
            "TEST",
            "<h1>WORKS</h1>");

        return Results.Ok("EMAIL SENT");
    });

app.Run();