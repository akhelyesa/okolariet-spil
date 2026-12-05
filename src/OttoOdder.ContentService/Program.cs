using OttoOdder.ContentService.Infrastructure.Messaging;
using OttoOdder.ContentService.Application.Interfaces;
using OttoOdder.ContentService.Application.Services;
using OttoOdder.ContentService.Infrastructure.Repositories;
using OttoOdder.ContentService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

var connectionString =
    builder.Configuration.GetConnectionString("ContentDatabase")
    ?? throw new InvalidOperationException(
        "Connection string ContentDatabase mangler.");

builder.Services.AddControllers();

builder.Services.AddDbContext<ContentDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddScoped<IQuizRepository, QuizRepository>();
builder.Services.AddScoped<QuizService>();
builder.Services.AddSingleton<IQuizSessionRepository, QuizSessionRepository>();
builder.Services.AddScoped<IInfoPageRepository, InfoPageRepository>();
builder.Services.AddScoped<QuizPlayService>();
builder.Services.AddScoped<InfoPageService>();
builder.Services.AddScoped<IWasteHierarchyRepository, WasteHierarchyRepository>();
builder.Services.AddScoped<WasteHierarchyService>();
builder.Services.AddDaprClient();
builder.Services.AddScoped<IQuizEventPublisher, DaprQuizEventPublisher>();

var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Jwt:Key mangler.");

var jwtIssuer = builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException("Jwt:Issuer mangler.");

var jwtAudience = builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException("Jwt:Audience mangler.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtIssuer,

            ValidateAudience = true,
            ValidAudience = jwtAudience,

            ValidateLifetime = true,
            RequireExpirationTime = true,
            ClockSkew = TimeSpan.Zero,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey)),

            ValidAlgorithms = new[]
            {
                SecurityAlgorithms.HmacSha256
            },

            RoleClaimType = "role",
            NameClaimType = "unique_name"
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

if (app.Environment.IsDevelopment() &&
    app.Configuration.GetValue<bool>("Database:ApplyMigrations"))
{
    using var scope = app.Services.CreateScope();

    var context = scope.ServiceProvider
        .GetRequiredService<ContentDbContext>();

    await context.Database.MigrateAsync();
}

// Configure the HTTP request pipeline.

if (!app.Configuration.GetValue<bool>("DisableHttpsRedirection"))
{
    app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
