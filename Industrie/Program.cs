using Industrie.Components;
using Industrie.Data;
using Industrie.Services;
using Microsoft.EntityFrameworkCore;
using Radzen;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddRadzenComponents();

// Ajouter SignalR
builder.Services.AddSignalR();

// 1. Enregistrement du service de chiffrement
builder.Services.AddSingleton<IEncryptionService, EncryptionService>();

// Les services de notification
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<DialogService>();
builder.Services.AddScoped<TooltipService>();
builder.Services.AddScoped<ContextMenuService>();

builder.Services.AddScoped<IMachineService, MachineService>();

var hseConnectionString = builder.Configuration.GetConnectionString("HseDbConnection");

// 2. Configuration d'EF Core avec DbContextFactory pour Blazor
builder.Services.AddDbContextFactory<ApplicationDbContext>((sp, options) =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    options.UseSqlServer(config.GetConnectionString("DefaultConnection"));
});

// ── Autorisation (TEST LOCAL : authentification désactivée) ──
builder.Services.AddAuthorization(options =>
{
    // La policy "Responsable" est ouverte à tout le monde
    options.AddPolicy("Responsable", policy => policy.RequireAssertion(_ => true));
});
builder.Services.AddCascadingAuthenticationState();

// ── Services ──
builder.Services.AddScoped<ActiveDirectoryService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseAntiforgery();
app.MapStaticAssets();
app.UseAuthorization();

// Composants Blazor
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();