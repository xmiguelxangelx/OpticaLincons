using Microsoft.EntityFrameworkCore;
using Optica.Models;

var builder = WebApplication.CreateBuilder(args);

// ===== Configuración de la cadena de conexión =====
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<OpticaContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// ===== MVC y Razor Views =====
builder.Services.AddControllersWithViews();

// ===== IHttpContextAccessor (para acceder a sesión en las vistas) =====
builder.Services.AddHttpContextAccessor();

// ===== Sesiones (para guardar Usuario y Rol) =====
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// ===== Middleware =====
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();
app.UseSession();  // ✅ Activamos sesión

// ===== Rutas =====
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
