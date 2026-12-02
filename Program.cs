using Microsoft.AspNetCore.DataProtection;
using SocialStreakReminder.Components;
using SocialStreakReminder.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<IAuthService, UnconfiguredAuthService>();
builder.Services.AddScoped<IStreakRepository, UnconfiguredStreakRepository>();
builder.Services.AddScoped<StreakStore>();
if (builder.Environment.IsDevelopment())
{
    var keys = Directory.CreateDirectory(Path.Combine(builder.Environment.ContentRootPath, "obj", "development-keys"));
    builder.Services.AddDataProtection().PersistKeysToFileSystem(keys);
}

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
    app.UseHttpsRedirection();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
