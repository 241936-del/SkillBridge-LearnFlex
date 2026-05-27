using Microsoft.EntityFrameworkCore;
using SkillBridge.Components;
using SkillBridge.Data;
using SkillBridge.Hubs;
using SkillBridge.Services;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// BLAZOR SERVER
// ==========================================
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// ==========================================
// DATABASE
// ==========================================
builder.Services.AddDbContextFactory<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Optional scoped DbContext
builder.Services.AddScoped(sp =>
    sp.GetRequiredService<IDbContextFactory<ApplicationDbContext>>()
      .CreateDbContext());

// ==========================================
// CONTROLLERS
// ==========================================
builder.Services.AddControllers();

// ==========================================
// SIGNALR
// ==========================================
builder.Services.AddSignalR();

// ==========================================
// SERVICES
// ==========================================
builder.Services.AddSingleton<AuthService>();

builder.Services.AddScoped<EmailService>();

// ==========================================
// SWAGGER
// ==========================================
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ==========================================
// DEVELOPMENT
// ==========================================
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ==========================================
// MIDDLEWARE
// ==========================================
app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseAntiforgery();

// ==========================================
// MAP CONTROLLERS
// ==========================================
app.MapControllers();

// ==========================================
// SIGNALR HUB
// ==========================================
app.MapHub<ChatHub>("/chathub");

// ==========================================
// BLAZOR APP
// ==========================================
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();