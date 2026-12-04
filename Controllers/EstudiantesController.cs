using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SistemaGestionAcademica.Models;

namespace SistemaGestionAcademica.Controllers;

[Authorize(Roles = "Administrador")]
public class EstudiantesController : Controller
{
    private readonly AcademicoContext _context;

    public EstudiantesController(AcademicoContext context)
    {
        _context = context;
    }

    // Consultar estudiantes
    public async Task<IActionResult> Index(
    int? grado,
    string? seccion,
    string? buscar,
    int pagina = 1)
    {
        const int cantidad = 20;

        var consulta = _context.Estudiantes
            .Include(e => e.IdUsuarioNavigation)
            .AsNoTracking()
            .AsQueryable();

        ViewBag.Conteos = await _context.Estudiantes
            .GroupBy(e => e.Grado)
            .Select(g => new
            {
                Grado = g.Key,
                Total = g.Count()
            })
            .ToDictionaryAsync(g => g.Grado, g => g.Total);

        ViewBag.Secciones = await _context.Estudiantes
            .Where(e => !grado.HasValue || e.Grado == grado)
            .Select(e => e.Seccion)
            .Distinct()
            .OrderBy(s => s)
            .ToListAsync();

        if (grado.HasValue)
        {
            consulta = consulta.Where(e => e.Grado == grado);
        }

        if (!string.IsNullOrWhiteSpace(seccion))
        {
            consulta = consulta.Where(e => e.Seccion == seccion);
        }

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            buscar = buscar.Trim();

            consulta = consulta.Where(e =>
                e.Cedula.Contains(buscar) ||
                (e.Nombre + " " + e.Apellido).Contains(buscar));
        }

        var total = await consulta.CountAsync();

        var totalPaginas = Math.Max(
            1, (int)Math.Ceiling(total / (double)cantidad));

        pagina = Math.Clamp(pagina, 1, totalPaginas);

        ViewBag.Grado = grado;
        ViewBag.Seccion = seccion;
        ViewBag.Buscar = buscar;
        ViewBag.Pagina = pagina;
        ViewBag.TotalPaginas = totalPaginas;
        ViewBag.Total = total;

        var estudiantes = await consulta
            .OrderBy(e => e.Grado)
            .ThenBy(e => e.Seccion)
            .ThenBy(e => e.Apellido)
            .ThenBy(e => e.Nombre)
            .ThenBy(e => e.IdEstudiante)
            .Skip((pagina - 1) * cantidad)
            .Take(cantidad)
            .ToListAsync();

        return View(estudiantes);
    }

    // Consultar detalles
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var estudiante = await _context.Estudiantes
            .Include(e => e.IdUsuarioNavigation)
            .FirstOrDefaultAsync(e => e.IdEstudiante == id);

        if (estudiante == null)
        {
            return NotFound();
        }

        return View(estudiante);
    }

    // Mostrar formulario de registro
    public async Task<IActionResult> Create()
    {
        await CargarUsuarios();

        return View(new EstudianteViewModel());
    }

    // Registrar estudiante
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        EstudianteViewModel modelo)
    {
        LimpiarDatos(modelo);

        await ValidarEstudiante(modelo);

        if (!ModelState.IsValid)
        {
            await CargarUsuarios(modelo.IdUsuario);
            return View(modelo);
        }

        var estudiante = new Estudiante
        {
            Cedula = modelo.Cedula,
            Nombre = modelo.Nombre,
            Apellido = modelo.Apellido,
            IdUsuario = modelo.IdUsuario,
            Grado = modelo.Grado,
            Seccion = modelo.Seccion
        };

        _context.Estudiantes.Add(estudiante);

        try
        {
            await _context.SaveChangesAsync();

            TempData["Mensaje"] =
                "Estudiante registrado correctamente.";
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("",
                "No fue posible registrar el estudiante.");

            await CargarUsuarios(modelo.IdUsuario);
            return View(modelo);
        }

        return RedirectToAction(nameof(Index));
    }

    // Mostrar formulario de edición
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var estudiante = await _context.Estudiantes.FindAsync(id);

        if (estudiante == null)
        {
            return NotFound();
        }

        var modelo = new EstudianteViewModel
        {
            IdEstudiante = estudiante.IdEstudiante,
            Cedula = estudiante.Cedula,
            Nombre = estudiante.Nombre,
            Apellido = estudiante.Apellido,
            IdUsuario = estudiante.IdUsuario,
            Grado = estudiante.Grado,
            Seccion = estudiante.Seccion
        };

        await CargarUsuarios(
            estudiante.IdUsuario,
            estudiante.IdEstudiante);

        return View(modelo);
    }

    // Actualizar estudiante
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id, EstudianteViewModel modelo)
    {
        if (id != modelo.IdEstudiante)
        {
            return NotFound();
        }

        var estudiante = await _context.Estudiantes.FindAsync(id);

        if (estudiante == null)
        {
            return NotFound();
        }

        LimpiarDatos(modelo);

        await ValidarEstudiante(modelo, id);

        if (!ModelState.IsValid)
        {
            await CargarUsuarios(modelo.IdUsuario, id);
            return View(modelo);
        }

        var tieneMatriculas = await _context.Matriculas
            .AnyAsync(m => m.IdEstudiante == id);

        if (tieneMatriculas &&
            (estudiante.Grado != modelo.Grado ||
             estudiante.Seccion != modelo.Seccion))
        {
            ModelState.AddModelError(
                string.Empty,
                "No se puede cambiar el grado o sección de un estudiante con matrículas registradas.");

            await CargarUsuarios(
                modelo.IdUsuario,
                modelo.IdEstudiante);

            return View(modelo);
        }

        estudiante.Cedula = modelo.Cedula;
        estudiante.Nombre = modelo.Nombre;
        estudiante.Apellido = modelo.Apellido;
        estudiante.IdUsuario = modelo.IdUsuario;
        estudiante.Grado = modelo.Grado;
        estudiante.Seccion = modelo.Seccion;

        try
        {
            await _context.SaveChangesAsync();

            TempData["Mensaje"] =
                "Estudiante actualizado correctamente.";
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("",
                "No fue posible actualizar el estudiante.");

            await CargarUsuarios(modelo.IdUsuario, id);
            return View(modelo);
        }

        return RedirectToAction(nameof(Index));
    }

    // Mostrar confirmación de eliminación
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var estudiante = await _context.Estudiantes
            .Include(e => e.IdUsuarioNavigation)
            .FirstOrDefaultAsync(e => e.IdEstudiante == id);

        if (estudiante == null)
        {
            return NotFound();
        }

        return View(estudiante);
    }

    // Eliminar estudiante
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var estudiante = await _context.Estudiantes
            .Include(e => e.Matriculas)
            .FirstOrDefaultAsync(e => e.IdEstudiante == id);

        if (estudiante == null)
        {
            return NotFound();
        }

        if (estudiante.Matriculas.Any())
        {
            TempData["Error"] =
                "No puede eliminar un estudiante que tenga matrículas asociadas.";

            return RedirectToAction(nameof(Index));
        }

        _context.Estudiantes.Remove(estudiante);

        try
        {
            await _context.SaveChangesAsync();

            TempData["Mensaje"] =
                "Estudiante eliminado correctamente.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] =
                "No fue posible eliminar el estudiante.";
        }

        return RedirectToAction(nameof(Index));
    }

    // Cargar cuentas disponibles con rol Estudiante
    private async Task CargarUsuarios(
        int? usuarioSeleccionado = null,
        int? idEstudiante = null)
    {
        var usuarios = await _context.Usuarios
            .Where(u =>
                u.IdRolNavigation.NombreRol == "Estudiante" &&
                u.Profesore == null &&
                (u.Estudiante == null ||
                 u.Estudiante.IdEstudiante == idEstudiante))
            .OrderBy(u => u.NombreUsuario)
            .ToListAsync();

        ViewBag.IdUsuario = new SelectList(
            usuarios,
            "IdUsuario",
            "NombreUsuario",
            usuarioSeleccionado);
    }

    // Limpiar espacios innecesarios
    private void LimpiarDatos(EstudianteViewModel modelo)
    {
        modelo.Cedula =
            modelo.Cedula?.Trim() ?? string.Empty;

        modelo.Nombre =
            modelo.Nombre?.Trim() ?? string.Empty;

        modelo.Apellido =
            modelo.Apellido?.Trim() ?? string.Empty;

        modelo.Seccion = (modelo.Seccion ?? string.Empty)
            .Trim()
            .ToUpperInvariant();
    }

    // Validar información del estudiante
    private async Task ValidarEstudiante(
        EstudianteViewModel modelo,
        int? idEstudiante = null)
    {
        if (string.IsNullOrWhiteSpace(modelo.Cedula))
        {
            ModelState.AddModelError("Cedula",
                "Ingrese la cédula del estudiante.");
        }

        if (string.IsNullOrWhiteSpace(modelo.Nombre))
        {
            ModelState.AddModelError("Nombre",
                "Ingrese el nombre del estudiante.");
        }

        if (string.IsNullOrWhiteSpace(modelo.Apellido))
        {
            ModelState.AddModelError("Apellido",
                "Ingrese los apellidos del estudiante.");
        }

        var cedulaExiste = await _context.Estudiantes
            .AnyAsync(e =>
                e.Cedula == modelo.Cedula &&
                e.IdEstudiante != idEstudiante);

        if (cedulaExiste)
        {
            ModelState.AddModelError("Cedula",
                "Esta cédula ya se encuentra registrada.");
        }

        var usuarioValido = await _context.Usuarios
            .AnyAsync(u =>
                u.IdUsuario == modelo.IdUsuario &&
                u.IdRolNavigation.NombreRol == "Estudiante" &&
                u.Profesore == null &&
                (u.Estudiante == null ||
                 u.Estudiante.IdEstudiante == idEstudiante));

        if (!usuarioValido)
        {
            ModelState.AddModelError("IdUsuario",
                "Seleccione una cuenta de estudiante disponible.");
        }

        if (modelo.Grado < 1 || modelo.Grado > 6)
{
    ModelState.AddModelError(
        nameof(modelo.Grado),
        "Seleccione un grado válido.");
}

if (string.IsNullOrWhiteSpace(modelo.Seccion))
{
    ModelState.AddModelError(
        nameof(modelo.Seccion),
        "Ingrese la sección.");
}
    }
}