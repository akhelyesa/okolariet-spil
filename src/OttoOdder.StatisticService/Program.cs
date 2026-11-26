using Microsoft.EntityFrameworkCore;
using OttoOdder.StatisticService.Application.Handlers;
using OttoOdder.StatisticService.Application.Interfaces;
using OttoOdder.StatisticService.Application.Services;
using OttoOdder.StatisticService.Domain;
using OttoOdder.StatisticService.Infrastructure.Data;
using OttoOdder.StatisticService.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddDapr();
builder.Services.AddDaprClient();

var connectionString =
    builder.Configuration.GetConnectionString("StatisticsDatabase")
    ?? throw new InvalidOperationException(
        "Connection string StatisticsDatabase mangler");

builder.Services.AddDbContext<StatisticsDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<IQuizResultRepository, QuizResultRepository>();
builder.Services.AddSingleton<ScoreCalculator>();
builder.Services.AddScoped<QuizCompletedHandler>();
builder.Services.AddScoped<QuizStatisticsService>();

var app = builder.Build();

if (app.Environment.IsDevelopment() &&
    app.Configuration.GetValue<bool>("Database:ApplyMigrations"))
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider
        .GetRequiredService<StatisticsDbContext>();
    await context.Database.MigrateAsync();
}

if (!app.Configuration.GetValue<bool>("DisableHttpsRedirection"))
{
    app.UseHttpsRedirection();
}
app.UseCloudEvents();
app.UseAuthorization();
app.MapSubscribeHandler();
app.MapControllers();

app.Run();