using OttoOdder.Web.ApiClients;
using OttoOdder.Web.Components;
using OttoOdder.Web.Components.Features.PlayQuiz;
using OttoOdder.Web.Components.Features.StartScreen;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Elyesa
builder.Services.AddHttpClient<ContentApiClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ContentService:BaseUrl"]
        ?? throw new InvalidOperationException("ContentService:BaseUrl is not set"));
});

// Erjon
builder.Services.AddScoped<StartScreenService>();
builder.Services.AddScoped<IPlayQuizService, PlayQuizService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();