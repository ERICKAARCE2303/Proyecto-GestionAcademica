using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using SistemaGestionAcademica.Models;

namespace SistemaGestionAcademica.Controllers;

public class LoginController : Controller
{
    private readonly AcademicoContext _context;
    private readonly IPasswordHasher<Usuario> _passwordHasher;

    public LoginController(
        AcademicoContext context,
        IPasswordHasher<Usuario> passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Index()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        return View();
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(LoginViewModel modelo)
    {
        if (!ModelState.IsValid)
        {
            return View(modelo);
        }

        var usuario = await _context.Set<Usuario>()
            .Include(u => u.IdRolNavigation)
            .FirstOrDefaultAsync(u =>
                u.NombreUsuario == modelo.NombreUsuario);

        if (usuario == null)
        {
            ModelState.AddModelError("",
                "Usuario o contraseña incorrectos.");

            return View(modelo);
        }

        var resultado = _passwordHasher.VerifyHashedPassword(
            usuario,
            usuario.ContrasenaHash,
            modelo.Contrasena);

        if (resultado == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError("",
                "Usuario o contraseña incorrectos.");

            return View(modelo);
        }

        if (resultado == PasswordVerificationResult.SuccessRehashNeeded)
        {
            usuario.ContrasenaHash = _passwordHasher.HashPassword(
                usuario, modelo.Contrasena);

            await _context.SaveChangesAsync();
        }

        string nombreCompleto = usuario.NombreUsuario;

        if (usuario.IdRolNavigation.NombreRol == "Profesor")
        {
            var profesor = await _context.Profesores
                .AsNoTracking()
                .FirstOrDefaultAsync(p =>
                    p.IdUsuario == usuario.IdUsuario);

            if (profesor != null)
            {
                nombreCompleto =
                    profesor.Nombre + " " + profesor.Apellido;
            }
        }
        else if (usuario.IdRolNavigation.NombreRol == "Estudiante")
        {
            var estudiante = await _context.Estudiantes
                .AsNoTracking()
                .FirstOrDefaultAsync(e =>
                    e.IdUsuario == usuario.IdUsuario);

            if (estudiante != null)
            {
                nombreCompleto =
                    estudiante.Nombre + " " + estudiante.Apellido;
            }
        }
        else if (usuario.IdRolNavigation.NombreRol == "Administrador")
        {
            nombreCompleto = "Administrador";
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier,
                usuario.IdUsuario.ToString()),

            new Claim(ClaimTypes.Name,
                usuario.NombreUsuario),

            new Claim(ClaimTypes.Role,
                usuario.IdRolNavigation.NombreRol),

            new Claim("NombreCompleto", nombreCompleto),

            new Claim(
                "VersionSesion",
                Convert.ToHexString(
                    System.Security.Cryptography.SHA256.HashData(
                        System.Text.Encoding.UTF8.GetBytes(
                            usuario.ContrasenaHash))))
        };

        var identidad = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identidad));

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CerrarSesion()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        return RedirectToAction("Index", "Login");
    }

    [HttpGet]
    [Authorize]
    public IActionResult AccesoDenegado()
    {
        return View();
    }
}