using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SistemaGestionAcademica.Models;

namespace SistemaGestionAcademica.Controllers;

[Authorize(Roles = "Administrador")]
public class ProfesoresController : Controller
{
    private readonly AcademicoContext _context;

    public ProfesoresController(AcademicoContext context)
    {
        _context = context;
    }

    // Consultar profesores
    public async Task<IActionResult> Index()
    {
        var profesores = await _context.Profesores
            .Include(p => p.IdUsuarioNavigation)
            .Include(p => p.IdMateriaNavigation)
            .OrderBy(p => p.IdProfesor)
            .ToListAsync();

        return View(profesores);
    }

    // Consultar detalles
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var profesor = await _context.Profesores
            .Include(p => p.IdUsuarioNavigation)
            .Include(p => p.IdMateriaNavigation)
            .FirstOrDefaultAsync(p => p.IdProfesor == id);

        if (profesor == null)
        {
            return NotFound();
        }

        return View(profesor);
    }

    // Mostrar formulario de registro
    public async Task<IActionResult> Create()
    {
        await CargarListas();

        return View(new ProfesorViewModel());
    }

    // Registrar profesor
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        ProfesorViewModel modelo)
    {
        LimpiarDatos(modelo);

        await ValidarProfesor(modelo);

        if (!ModelState.IsValid)
        {
            await CargarListas(
                modelo.IdUsuario,
                modelo.IdMateria);

            return View(modelo);
        }

        var profesor = new Profesore
        {
            Cedula = modelo.Cedula,
            Nombre = modelo.Nombre,
            Apellido = modelo.Apellido,
            IdUsuario = modelo.IdUsuario,
            IdMateria = modelo.IdMateria
        };

        _context.Profesores.Add(profesor);

        try
        {
            await _context.SaveChangesAsync();

            TempData["Mensaje"] =
                "Profesor registrado correctamente.";
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("",
                "No fue posible registrar el profesor.");

            await CargarListas(
                modelo.IdUsuario,
                modelo.IdMateria);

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

        var profesor = await _context.Profesores.FindAsync(id);

        if (profesor == null)
        {
            return NotFound();
        }

        var modelo = new ProfesorViewModel
        {
            IdProfesor = profesor.IdProfesor,
            Cedula = profesor.Cedula,
            Nombre = profesor.Nombre,
            Apellido = profesor.Apellido,
            IdUsuario = profesor.IdUsuario,
            IdMateria = profesor.IdMateria
        };

        await CargarListas(
            profesor.IdUsuario,
            profesor.IdMateria,
            profesor.IdProfesor);

        return View(modelo);
    }

    // Actualizar profesor
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id, ProfesorViewModel modelo)
    {
        if (id != modelo.IdProfesor)
        {
            return NotFound();
        }

        var profesor = await _context.Profesores
            .Include(p => p.Cursos)
            .FirstOrDefaultAsync(p => p.IdProfesor == id);

        if (profesor == null)
        {
            return NotFound();
        }

        LimpiarDatos(modelo);

        await ValidarProfesor(modelo, id);

        if (profesor.IdMateria != modelo.IdMateria &&
            profesor.Cursos.Any())
        {
            ModelState.AddModelError("IdMateria",
                "No puede cambiar la materia de un profesor que tenga cursos asociados.");
        }

        if (!ModelState.IsValid)
        {
            await CargarListas(
                modelo.IdUsuario,
                modelo.IdMateria,
                id);

            return View(modelo);
        }

        try
        {
            await _context.Profesores
                .Where(p => p.IdProfesor == id)
                .ExecuteUpdateAsync(p => p
                    .SetProperty(x => x.Cedula, modelo.Cedula)
                    .SetProperty(x => x.Nombre, modelo.Nombre)
                    .SetProperty(x => x.Apellido, modelo.Apellido)
                    .SetProperty(x => x.IdUsuario, modelo.IdUsuario)
                    .SetProperty(x => x.IdMateria, modelo.IdMateria));

            TempData["Mensaje"] =
                "Profesor actualizado correctamente.";
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("",
                "No fue posible actualizar el profesor.");

            await CargarListas(
                modelo.IdUsuario,
                modelo.IdMateria,
                id);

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

        var profesor = await _context.Profesores
            .Include(p => p.IdUsuarioNavigation)
            .Include(p => p.IdMateriaNavigation)
            .FirstOrDefaultAsync(p => p.IdProfesor == id);

        if (profesor == null)
        {
            return NotFound();
        }

        return View(profesor);
    }

    // Eliminar profesor
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var profesor = await _context.Profesores
            .Include(p => p.Cursos)
            .FirstOrDefaultAsync(p => p.IdProfesor == id);

        if (profesor == null)
        {
            return NotFound();
        }

        if (profesor.Cursos.Any())
        {
            TempData["Error"] =
                "No puede eliminar un profesor que tenga cursos asociados.";

            return RedirectToAction(nameof(Index));
        }

        _context.Profesores.Remove(profesor);

        try
        {
            await _context.SaveChangesAsync();

            TempData["Mensaje"] =
                "Profesor eliminado correctamente.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] =
                "No fue posible eliminar el profesor.";
        }

        return RedirectToAction(nameof(Index));
    }

    // Cargar cuentas disponibles y materias
    private async Task CargarListas(
        int? usuarioSeleccionado = null,
        int? materiaSeleccionada = null,
        int? idProfesor = null)
    {
        var usuarios = await _context.Usuarios
            .Where(u =>
                u.IdRolNavigation.NombreRol == "Profesor" &&
                u.Estudiante == null &&
                (u.Profesore == null ||
                 u.Profesore.IdProfesor == idProfesor))
            .OrderBy(u => u.NombreUsuario)
            .ToListAsync();

        var materias = await _context.Materias
            .OrderBy(m => m.NombreMateria)
            .ToListAsync();

        ViewBag.IdUsuario = new SelectList(
            usuarios,
            "IdUsuario",
            "NombreUsuario",
            usuarioSeleccionado);

        ViewBag.IdMateria = new SelectList(
            materias,
            "IdMateria",
            "NombreMateria",
            materiaSeleccionada);
    }

    // Limpiar espacios innecesarios
    private void LimpiarDatos(ProfesorViewModel modelo)
    {
        modelo.Cedula =
            modelo.Cedula?.Trim() ?? string.Empty;

        modelo.Nombre =
            modelo.Nombre?.Trim() ?? string.Empty;

        modelo.Apellido =
            modelo.Apellido?.Trim() ?? string.Empty;
    }

    // Validar información del profesor
    private async Task ValidarProfesor(
        ProfesorViewModel modelo,
        int? idProfesor = null)
    {
        if (string.IsNullOrWhiteSpace(modelo.Cedula))
        {
            ModelState.AddModelError("Cedula",
                "Ingrese la cédula del profesor.");
        }

        if (string.IsNullOrWhiteSpace(modelo.Nombre))
        {
            ModelState.AddModelError("Nombre",
                "Ingrese el nombre del profesor.");
        }

        if (string.IsNullOrWhiteSpace(modelo.Apellido))
        {
            ModelState.AddModelError("Apellido",
                "Ingrese los apellidos del profesor.");
        }

        var cedulaExiste = await _context.Profesores
            .AnyAsync(p =>
                p.Cedula == modelo.Cedula &&
                p.IdProfesor != idProfesor);

        if (cedulaExiste)
        {
            ModelState.AddModelError("Cedula",
                "Esta cédula ya se encuentra registrada.");
        }

        var usuarioValido = await _context.Usuarios
            .AnyAsync(u =>
                u.IdUsuario == modelo.IdUsuario &&
                u.IdRolNavigation.NombreRol == "Profesor" &&
                u.Estudiante == null &&
                (u.Profesore == null ||
                 u.Profesore.IdProfesor == idProfesor));

        if (!usuarioValido)
        {
            ModelState.AddModelError("IdUsuario",
                "Seleccione una cuenta de profesor disponible.");
        }

        var materiaValida = await _context.Materias
            .AnyAsync(m => m.IdMateria == modelo.IdMateria);

        if (!materiaValida)
        {
            ModelState.AddModelError("IdMateria",
                "Seleccione una materia válida.");
        }
    }
}