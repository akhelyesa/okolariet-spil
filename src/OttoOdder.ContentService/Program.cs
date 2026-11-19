using OttoOdder.ContentService.Application.Interfaces;
using OttoOdder.ContentService.Application.Services;
using OttoOdder.ContentService.Infrastructure.Repositories;
using OttoOdder.ContentService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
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
builder.Services.AddScoped<QuizPlayService>();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
