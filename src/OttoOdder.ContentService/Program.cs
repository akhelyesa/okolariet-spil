using OttoOdder.ContentService.Application.Interfaces;
using OttoOdder.ContentService.Application.Services;
using OttoOdder.ContentService.Infrastructure.Repositories;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddSingleton<IQuizRepository, QuizRepository>();
builder.Services.AddScoped<QuizService>();
builder.Services.AddSingleton<IQuizSessionRepository, QuizSessionRepository>();
builder.Services.AddScoped<QuizPlayService>();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
