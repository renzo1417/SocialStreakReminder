using System.Net.Http.Headers;
using Microsoft.AspNetCore.DataProtection;
using SocialStreakReminder.Components;
using SocialStreakReminder.Data;
using SocialStreakReminder.Data.Supabase;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddSingleton(TimeProvider.System);

var supabaseOptions = new SupabaseOptions();
builder.Configuration.GetSection(SupabaseOptions.SectionName).Bind(supabaseOptions);
if (string.IsNullOrWhiteSpace(supabaseOptions.Url))
{
    supabaseOptions.Url = builder.Configuration["NEXT_PUBLIC_SUPABASE_URL"]
        ?? builder.Configuration["SUPABASE_URL"]
        ?? "";
}
if (string.IsNullOrWhiteSpace(supabaseOptions.PublishableKey))
{
    supabaseOptions.PublishableKey = builder.Configuration["NEXT_PUBLIC_SUPABASE_PUBLISHABLE_KEY"]
        ?? builder.Configuration["SUPABASE_PUBLISHABLE_KEY"]
        ?? "";
}

if (supabaseOptions.IsConfigured)
{
    var baseAddress = new Uri(supabaseOptions.Url.TrimEnd('/') + "/");
    builder.Services.AddSingleton(supabaseOptions);
    builder.Services.AddHttpClient("Supabase", client =>
    {
        client.BaseAddress = baseAddress;
        client.DefaultRequestHeaders.Add("apikey", supabaseOptions.PublishableKey);
        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    });
    builder.Services.AddScoped<SupabaseSessionManager>();
    builder.Services.AddScoped<IAuthService, SupabaseAuthService>();
    builder.Services.AddScoped<IStreakRepository, SupabaseStreakRepository>();
}
else
{
    builder.Services.AddScoped<IAuthService, UnconfiguredAuthService>();
    builder.Services.AddScoped<IStreakRepository, UnconfiguredStreakRepository>();
}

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
