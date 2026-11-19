using OttoOdder.Web.Components;
using OttoOdder.Web.Components.Features.StartScreen;
using OttoOdder.Web.ApiClients;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddSingleton<StartScreenService>();
    builder.Services.AddHttpClient<ContentApiClient>(client =>
    {
        client.BaseAddress = new Uri(builder.Configuration["ContentService:BaseUrl"]
        ?? throw new InvalidOperationException("ContentService:BaseUrl is not set"));
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
