using FrontBlazor_AppiGenericaCsharp.Components;

var builder = WebApplication.CreateBuilder(args);

// Agregar servicios de Blazor Server
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Configurar HttpClient para conectarse a la API
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("http://localhost:5034")
});

builder.Services.AddSingleton<FrontBlazor_AppiGenericaCsharp.Services.ApiService>();


// Registrar el servicio generico de la API
builder.Services.AddScoped<FrontBlazor_AppiGenericaCsharp.Services.ApiService>();

var app = builder.Build();

// Configurar el pipeline HTTP.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // HSTS es estándar en producción
    app.UseHsts();
}

app.UseHttpsRedirection();

// CAMBIO CLAVE PARA .NET 8: 
// Usamos UseStaticFiles en lugar de MapStaticAssets
app.UseStaticFiles();

app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();