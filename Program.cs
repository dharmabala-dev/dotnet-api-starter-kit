using ApiStarterX.Data;
using ApiStarterX.Middlewares;
using ApiStarterX.Models;
using ApiStarterX.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .CreateLogger();
builder.Host.UseSerilog();

// Add services
builder.Services.AddControllers();

// DbContext InMemory
builder.Services.AddDbContext<AppDbContext>(opts =>
    opts.UseInMemoryDatabase(builder.Configuration.GetConnectionString("Database") ?? "EventDb"));

// DI
builder.Services.AddTransient<CustomAccessManagementMiddleware>();
builder.Services.AddTransient<ExceptionHandlingMiddleware>();
builder.Services.AddScoped<IEventService, EventService>();
builder.Services.AddScoped<IAuditService, AuditService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddSingleton<IPasswordHasher, PasswordHasher>();
builder.Services.AddScoped<IRegistrationService, RegistrationService>();
builder.Services.AddScoped<IJwtService, JwtService>();

// JWT setup
var jwt = builder.Configuration.GetSection("Jwt");
var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwt["Issuer"],
            ValidAudience = jwt["Audience"],
            IssuerSigningKey = signingKey,
            RoleClaimType = ClaimTypes.Role,
            NameClaimType = ClaimTypes.NameIdentifier
        };
    });

builder.Services.AddAuthorization();

// Swagger with JWT auth
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "APIStarterX API",
        Version = "v1"
    });

   
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter 'Bearer' [space] and then your valid token.\n\nExample: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6..."
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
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

// build app
var app = builder.Build();


// middlewares
app.UseMiddleware<ApiStarterX.Middlewares.ExceptionHandlingMiddleware>();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<ApiStarterX.Middlewares.CustomAccessManagementMiddleware>();

app.MapControllers();

// Seed data
using (var scope = app.Services.CreateScope())
{
    var ctx = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    

    if (!ctx.Users.Any())
    {
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        ctx.Users.AddRange(
            new UserModel { Username = "admin", Email = "admin@demo", Role = "Admin", PasswordHash = hasher.Hash("Admin@123") },
            new UserModel { Username = "organizer", Email = "org@demo", Role = "Organizer", PasswordHash = hasher.Hash("Org@123") },
            new UserModel { Username = "user", Email = "user@demo", Role = "User", PasswordHash = hasher.Hash("User@123") }
        );
        ctx.SaveChanges();
    }

    if (!ctx.Events.Any())
    {
        ctx.Events.AddRange(
            new EventModel { Name = "Seed Event A", Date = DateTime.UtcNow.AddDays(7), Location = "Online", CreatedByUserId = ctx.Users.First().Id },
            new EventModel { Name = "Seed Event B", Date = DateTime.UtcNow.AddDays(14), Location = "Office", CreatedByUserId = ctx.Users.First().Id }
        );
        ctx.SaveChanges();
    }
}

app.Run();
