using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using SistemaGestionAcademica.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Conexión con SQL Server
builder.Services.AddDbContext<AcademicoContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("ConexionSQL")));

// Protección de contraseñas
builder.Services.AddScoped<IPasswordHasher<Usuario>,
    PasswordHasher<Usuario>>();

// Autenticación mediante cookies
builder.Services.AddAuthentication(
    CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login/Index";
        options.AccessDeniedPath = "/Login/AccesoDenegado";
        options.ExpireTimeSpan = TimeSpan.FromHours(2);
        options.SlidingExpiration = true;

        options.Events.OnValidatePrincipal = async context =>
        {
            var identificador = context.Principal?
                .FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?
                .Value;

            var rolActual = context.Principal?
                .FindFirst(System.Security.Claims.ClaimTypes.Role)?
                .Value;

            var nombreUsuario = context.Principal?
                .Identity?.Name;

            var versionSesion = context.Principal?
                .FindFirst("VersionSesion")?.Value;

            var db = context.HttpContext.RequestServices
                .GetRequiredService<AcademicoContext>();

            Usuario? usuario = null;

            if (int.TryParse(identificador, out int idUsuario))
            {
                usuario = await db.Usuarios
                    .AsNoTracking()
                    .Include(u => u.IdRolNavigation)
                    .FirstOrDefaultAsync(u =>
                        u.IdUsuario == idUsuario);
            }

            var versionActual = usuario == null
                ? null
                : Convert.ToHexString(
                    System.Security.Cryptography.SHA256.HashData(
                        System.Text.Encoding.UTF8.GetBytes(
                            usuario.ContrasenaHash)));

            if (usuario == null ||
                usuario.IdRolNavigation.NombreRol != rolActual ||
                usuario.NombreUsuario != nombreUsuario ||
                versionActual != versionSesion)
            {
                context.RejectPrincipal();

                await Microsoft.AspNetCore.Authentication
                    .AuthenticationHttpContextExtensions.SignOutAsync(
                        context.HttpContext,
                        CookieAuthenticationDefaults.AuthenticationScheme);
            }
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// Creación del administrador inicial
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<AcademicoContext>();

    var passwordHasher = scope.ServiceProvider
        .GetRequiredService<IPasswordHasher<Usuario>>();

    var contrasena = app.Configuration[
        "AdministradorInicial:Contrasena"];

    var rolAdministrador = context.Set<Role>()
        .FirstOrDefault(r => r.NombreRol == "Administrador");

    var existeAdministrador = context.Set<Usuario>()
        .Any(u => u.NombreUsuario == "admin");

    if (!existeAdministrador &&
        rolAdministrador != null &&
        !string.IsNullOrWhiteSpace(contrasena))
    {
        var administrador = new Usuario
        {
            NombreUsuario = "admin",
            IdRol = rolAdministrador.IdRol
        };

        administrador.ContrasenaHash =
            passwordHasher.HashPassword(
                administrador, contrasena);

        context.Set<Usuario>().Add(administrador);
        context.SaveChanges();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}/{id?}");

app.Run();