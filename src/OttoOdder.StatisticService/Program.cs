using OttoOdder.StatisticService.Application.Handlers;
using OttoOdder.StatisticService.Application.Interfaces;
using OttoOdder.StatisticService.Application.Services;
using OttoOdder.StatisticService.Domain;
using OttoOdder.StatisticService.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddDapr();
builder.Services.AddDaprClient();

builder.Services.AddSingleton<IQuizResultRepository, QuizResultRepository>();
builder.Services.AddSingleton<ScoreCalculator>();
builder.Services.AddScoped<QuizCompletedHandler>();
builder.Services.AddScoped<QuizStatisticsService>();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapSubscribeHandler();
app.MapControllers();

app.Run();