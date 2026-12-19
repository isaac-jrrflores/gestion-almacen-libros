using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Proyecto_Experiencias.Data;
using Proyecto_Experiencias.Models;
using Proyecto_Experiencias.Services;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDbContext<AlmacenLibrosContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("AlmacenConnection")));

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IAuditoriaService, AuditoriaService>();
builder.Services.AddScoped<IAuditoriaService, AuditoriaService>();
builder.Services.AddHostedService<SlaAlertasBackgroundService>();

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

    // Renombrar los roles antiguos (solo ocurre una vez)
    var renombres = new Dictionary<string, string>
    {
        { "Administrador", RolesApp.Gerente },
        { "Supervisor", RolesApp.Gestor },
        { "Trabajador", RolesApp.Organizador }
    };
    foreach (var (viejo, nuevo) in renombres)
    {
        var rolViejo = await roleManager.FindByNameAsync(viejo);
        if (rolViejo != null && await roleManager.FindByNameAsync(nuevo) == null)
        {
            rolViejo.Name = nuevo;
            await roleManager.UpdateAsync(rolViejo);
        }
    }

    // Crear los que falten
    foreach (var rol in new[] { RolesApp.Gerente, RolesApp.Gestor, RolesApp.Organizador, RolesApp.Empaquetador })
    {
        if (!await roleManager.RoleExistsAsync(rol))
            await roleManager.CreateAsync(new IdentityRole(rol));
    }

    // Tu usuario principal es Gerente
    // Buscar si el usuario ya existe
    var admin = await userManager.Users.FirstOrDefaultAsync(u => u.Email == "hola@gmail.com");

    if (admin == null)
    {
        // Si no existe, crearlo desde cero
        admin = new IdentityUser
        {
            UserName = "hola@gmail.com",
            Email = "hola@gmail.com",
            EmailConfirmed = true
        };
        await userManager.CreateAsync(admin, "Admin123*");
    }
    else
    {
        // Si ya exist�a, asegurarse de que el UserName sea el correo y resetear su contrase�a a la fuerza
        admin.UserName = "hola@gmail.com";
        admin.EmailConfirmed = true;
        await userManager.UpdateAsync(admin);

        var token = await userManager.GeneratePasswordResetTokenAsync(admin);
        await userManager.ResetPasswordAsync(admin, token, "Admin123*");
    }

    // Asignar el rol de Gerente
    if (!await userManager.IsInRoleAsync(admin, RolesApp.Gerente))
    {
        await userManager.AddToRoleAsync(admin, RolesApp.Gerente);
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString, sqlOptions =>
        sqlOptions.EnableRetryOnFailure()));