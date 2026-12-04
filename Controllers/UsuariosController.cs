using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SistemaGestionAcademica.Models;
using System.Security.Claims;

namespace SistemaGestionAcademica.Controllers;

[Authorize(Roles = "Administrador")]
public class UsuariosController : Controller
{
    private readonly AcademicoContext _context;
    private readonly IPasswordHasher<Usuario> _passwordHasher;

    public UsuariosController(
        AcademicoContext context,
        IPasswordHasher<Usuario> passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    // Consultar usuarios
    public async Task<IActionResult> Index()
    {
        var usuarios = await _context.Usuarios
            .Include(u => u.IdRolNavigation)
            .OrderBy(u => u.IdUsuario)
            .ToListAsync();

        return View(usuarios);
    }

    // Consultar detalles
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var usuario = await _context.Usuarios
            .Include(u => u.IdRolNavigation)
            .FirstOrDefaultAsync(u => u.IdUsuario == id);

        if (usuario == null)
        {
            return NotFound();
        }

        return View(usuario);
    }

    // Mostrar formulario de creación
    public async Task<IActionResult> Create()
    {
        await CargarRoles();

        return View(new UsuarioViewModel());
    }

    // Registrar usuario
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UsuarioViewModel modelo)
    {
        modelo.NombreUsuario = modelo.NombreUsuario.Trim();

        if (string.IsNullOrWhiteSpace(modelo.NombreUsuario))
        {
            ModelState.AddModelError("NombreUsuario",
                "Ingrese el nombre de usuario.");
        }

        if (string.IsNullOrWhiteSpace(modelo.Contrasena))
        {
            ModelState.AddModelError("Contrasena",
                "Ingrese una contraseña.");
        }

        if (await _context.Usuarios.AnyAsync(
            u => u.NombreUsuario == modelo.NombreUsuario))
        {
            ModelState.AddModelError("NombreUsuario",
                "El nombre de usuario ya existe.");
        }

        if (!await RolValido(modelo.IdRol))
        {
            ModelState.AddModelError("IdRol",
                "Seleccione un rol válido.");
        }

        if (!ModelState.IsValid)
        {
            await CargarRoles(modelo.IdRol);
            return View(modelo);
        }

        var usuario = new Usuario
        {
            NombreUsuario = modelo.NombreUsuario,
            IdRol = modelo.IdRol
        };

        usuario.ContrasenaHash = _passwordHasher.HashPassword(
            usuario, modelo.Contrasena!);

        _context.Usuarios.Add(usuario);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("",
                "No fue posible registrar el usuario.");

            await CargarRoles(modelo.IdRol);
            return View(modelo);
        }

        TempData["Mensaje"] = "Usuario registrado correctamente.";

        return RedirectToAction(nameof(Index));
    }

    // Mostrar formulario de edición
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var usuario = await _context.Usuarios.FindAsync(id);

        if (usuario == null)
        {
            return NotFound();
        }

        var modelo = new UsuarioViewModel
        {
            IdUsuario = usuario.IdUsuario,
            NombreUsuario = usuario.NombreUsuario,
            IdRol = usuario.IdRol
        };

        await CargarRoles(usuario.IdRol);

        return View(modelo);
    }

    // Actualizar usuario
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id, UsuarioViewModel modelo)
    {
        if (id != modelo.IdUsuario)
        {
            return NotFound();
        }

        var usuario = await _context.Usuarios
            .Include(u => u.Estudiante)
            .Include(u => u.Profesore)
            .FirstOrDefaultAsync(u => u.IdUsuario == id);

        if (usuario == null)
        {
            return NotFound();
        }

        modelo.NombreUsuario = modelo.NombreUsuario.Trim();

        if (string.IsNullOrWhiteSpace(modelo.NombreUsuario))
        {
            ModelState.AddModelError("NombreUsuario",
                "Ingrese el nombre de usuario.");
        }

        if (await _context.Usuarios.AnyAsync(u =>
            u.NombreUsuario == modelo.NombreUsuario &&
            u.IdUsuario != id))
        {
            ModelState.AddModelError("NombreUsuario",
                "El nombre de usuario ya existe.");
        }

        if (!await RolValido(modelo.IdRol))
        {
            ModelState.AddModelError("IdRol",
                "Seleccione un rol válido.");
        }

        if (usuario.NombreUsuario == "admin")
        {
            if (modelo.NombreUsuario != usuario.NombreUsuario)
            {
                ModelState.AddModelError("NombreUsuario",
                    "No puede cambiar el nombre del administrador inicial.");
            }

            if (modelo.IdRol != usuario.IdRol)
            {
                ModelState.AddModelError("IdRol",
                    "No puede cambiar el rol del administrador inicial.");
            }
        }

        var usuarioActual = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (usuarioActual == usuario.IdUsuario.ToString() &&
            modelo.IdRol != usuario.IdRol)
        {
            ModelState.AddModelError("IdRol",
                "No puede cambiar el rol de su propia cuenta.");
        }

        if ((usuario.Estudiante != null ||
             usuario.Profesore != null) &&
             modelo.IdRol != usuario.IdRol)
        {
            ModelState.AddModelError("IdRol",
                "No puede cambiar el rol de un usuario asociado a un estudiante o profesor.");
        }

        if (!ModelState.IsValid)
        {
            await CargarRoles(modelo.IdRol);
            return View(modelo);
        }

        usuario.NombreUsuario = modelo.NombreUsuario;
        usuario.IdRol = modelo.IdRol;

        if (!string.IsNullOrWhiteSpace(modelo.Contrasena))
        {
            usuario.ContrasenaHash = _passwordHasher.HashPassword(
                usuario, modelo.Contrasena);
        }

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("",
                "No fue posible actualizar el usuario.");

            await CargarRoles(modelo.IdRol);
            return View(modelo);
        }

        TempData["Mensaje"] = "Usuario actualizado correctamente.";

        return RedirectToAction(nameof(Index));
    }

    // Mostrar confirmación de eliminación
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var usuario = await _context.Usuarios
            .Include(u => u.IdRolNavigation)
            .FirstOrDefaultAsync(u => u.IdUsuario == id);

        if (usuario == null)
        {
            return NotFound();
        }

        return View(usuario);
    }

    // Eliminar usuario
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var usuario = await _context.Usuarios
            .Include(u => u.Estudiante)
            .Include(u => u.Profesore)
            .FirstOrDefaultAsync(u => u.IdUsuario == id);

        if (usuario == null)
        {
            return NotFound();
        }

        var usuarioActual = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (usuario.NombreUsuario == "admin" ||
            usuarioActual == usuario.IdUsuario.ToString())
        {
            TempData["Error"] =
                "No puede eliminar esta cuenta.";

            return RedirectToAction(nameof(Index));
        }

        if (usuario.Estudiante != null ||
            usuario.Profesore != null)
        {
            TempData["Error"] =
                "No puede eliminar un usuario asociado a un estudiante o profesor.";

            return RedirectToAction(nameof(Index));
        }

        _context.Usuarios.Remove(usuario);

        try
        {
            await _context.SaveChangesAsync();
            TempData["Mensaje"] =
                "Usuario eliminado correctamente.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] =
                "No fue posible eliminar el usuario.";
        }

        return RedirectToAction(nameof(Index));
    }

    // Cargar los roles disponibles
    private async Task CargarRoles(int? idRol = null)
    {
        var roles = await _context.Roles
            .Where(r => r.NombreRol == "Administrador" ||
                        r.NombreRol == "Profesor" ||
                        r.NombreRol == "Estudiante")
            .OrderBy(r => r.IdRol)
            .ToListAsync();

        ViewBag.IdRol = new SelectList(
            roles, "IdRol", "NombreRol", idRol);
    }

    // Validar el rol seleccionado
    private async Task<bool> RolValido(int idRol)
    {
        return await _context.Roles.AnyAsync(r =>
            r.IdRol == idRol &&
            (r.NombreRol == "Administrador" ||
             r.NombreRol == "Profesor" ||
             r.NombreRol == "Estudiante"));
    }
}