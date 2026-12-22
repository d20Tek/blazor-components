using D20Tek.BlazorComponents;
using D20Tek.FullSample.Ssr.Components;
using D20Tek.FullSample.Ssr.Services;

var builder = WebApplication.CreateBuilder(args);

// Static SSR only: no interactive render modes are registered, so every page renders on the server without a
// circuit or WebAssembly, and blazor.web.js provides enhanced navigation and form handling.
builder.Services.AddRazorComponents();
builder.Services.AddMarkdownRenderer();
builder.Services.AddScoped<RegistrationService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>();

app.Run();
