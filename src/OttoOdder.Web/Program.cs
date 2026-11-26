using OttoOdder.Web.ApiClients;
using OttoOdder.Web.Components;
using OttoOdder.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddHttpClient<ContentApiClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ContentService:BaseUrl"]
        ?? throw new InvalidOperationException("ContentService:BaseUrl is not set"));
});

builder.Services.AddScoped<AdminSession>();
builder.Services.AddHttpClient<AuthApiClient>(client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["AuthService:BaseUrl"]
        ?? throw new InvalidOperationException("AuthService:BaseUrl is not set")
    );
});

builder.Services.AddHttpClient<StatisticsApiClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["StatisticsService:BaseUrl"]
        ?? throw new InvalidOperationException("StatisticsService:BaseUrl is not set"));
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
if (!app.Configuration.GetValue<bool>("DisableHttpsRedirection"))
{
    app.UseHttpsRedirection();
}
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();