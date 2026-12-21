using D20Tek.FullSample.Ssr.Components;

var builder = WebApplication.CreateBuilder(args);

// Static SSR only: no interactive render modes are registered, so every page renders on the server without a
// circuit or WebAssembly, and blazor.web.js provides enhanced navigation and form handling.
builder.Services.AddRazorComponents();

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
