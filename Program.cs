using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using optica.Models; // tu DbContext

var builder = WebApplication.CreateBuilder(args);

// ==============================
// 1. Conexión a la base de datos
// ==============================
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<OpticaContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// ==============================
// 2. Configuración de Identity
// ==============================
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<OpticaContext>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

// ==============================
// 3. Middleware
// ==============================
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// ==============================
// 4. Rutas
// ==============================
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

// ==============================
// 5. Seeding de Roles y Usuarios
// ==============================
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await SeedRolesAndUsersAsync(services);
}

app.Run();

// ==============================
// MÉTODO DE SEEDING
// ==============================
async Task SeedRolesAndUsersAsync(IServiceProvider serviceProvider)
{
    var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

    // Definimos los roles
    string[] roleNames = { "Administrador", "Empleado", "Optometra", "Cliente" };


    foreach (var roleName in roleNames)
    {
        if (!await roleManager.RoleExistsAsync(roleName))
        {
            await roleManager.CreateAsync(new IdentityRole(roleName));
        }
    }

    // Crear usuario Administrador
    var adminEmail = "admin@optica.com";
    var adminPassword = "Admin123*";

    if (await userManager.FindByEmailAsync(adminEmail) == null)
    {
        var admin = new IdentityUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true
        };
        await userManager.CreateAsync(admin, adminPassword);
        await userManager.AddToRoleAsync(admin, "Administrador");
    }

    // Crear usuario Empleado (Recepcionista + Vendedor + Inventarista)
    var empleadoEmail = "empleado@optica.com";
    var empleadoPassword = "Empleado123*";

    if (await userManager.FindByEmailAsync(empleadoEmail) == null)
    {
        var empleado = new IdentityUser
        {
            UserName = empleadoEmail,
            Email = empleadoEmail,
            EmailConfirmed = true
        };
        await userManager.CreateAsync(empleado, empleadoPassword);
        await userManager.AddToRoleAsync(empleado, "Empleado");
    }

    // Crear usuario Optometra
    var optometraEmail = "optometra@optica.com";
    var optometraPassword = "Optometra123*";

    if (await userManager.FindByEmailAsync(optometraEmail) == null)
    {
        var optometra = new IdentityUser
        {
            UserName = optometraEmail,
            Email = optometraEmail,
            EmailConfirmed = true
        };
        await userManager.CreateAsync(optometra, optometraPassword);
        await userManager.AddToRoleAsync(optometra, "Optometra");
    }
    // Crear usuario Cliente
    var clienteEmail = "cliente@optica.com";
    var clientePassword = "Cliente123*";

    if (await userManager.FindByEmailAsync(clienteEmail) == null)
    {
        var cliente = new IdentityUser
        {
            UserName = clienteEmail,
            Email = clienteEmail,
            EmailConfirmed = true
        };
        await userManager.CreateAsync(cliente, clientePassword);
        await userManager.AddToRoleAsync(cliente, "Cliente");
    }

}
