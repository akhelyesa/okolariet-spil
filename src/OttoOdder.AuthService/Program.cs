using Microsoft.EntityFrameworkCore;
using OttoOdder.AuthService.Application.Interfaces;
using OttoOdder.AuthService.Infrastructure.Data;
using OttoOdder.AuthService.Infrastructure.Repositories;
using OttoOdder.AuthService.Infrastructure.Security;
using OttoOdder.AuthService.Application.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddDbContext<AuthDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("AuthDatabase")));

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IPasswordService, PasswordService>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<LoginService>();
builder.Services.AddScoped<ILoginAttemptRepository, LoginAttemptRepository>();

builder.Services.AddAuthorization();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();

    var context = scope.ServiceProvider
        .GetRequiredService<AuthDbContext>();

        if (app.Configuration.GetValue<bool>("Database:ApplyMigrations"))
    {
    await context.Database.MigrateAsync();
    }

    var passwordService = scope.ServiceProvider
        .GetRequiredService<IPasswordService>();

    await AuthDbSeeder.SeedAdminAsync(
        context,
        passwordService,
        app.Configuration);
}

// Configure the HTTP request pipeline.

if (!app.Configuration.GetValue<bool>("DisableHttpsRedirection"))
{
    app.UseHttpsRedirection();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
