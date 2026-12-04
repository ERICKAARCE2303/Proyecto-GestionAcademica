using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SistemaGestionAcademica.Models;

namespace SistemaGestionAcademica.Controllers;

[Authorize(Roles = "Administrador")]
public class CursosController : Controller
{
    private readonly AcademicoContext _context;

    public CursosController(AcademicoContext context)
    {
        _context = context;
    }

    // Consultar cursos
    public async Task<IActionResult> Index()
    {
        var cursos = await _context.Cursos
            .Include(c => c.IdMateriaNavigation)
            .Include(c => c.Profesore)
            .OrderBy(c => c.Grado)
            .ThenBy(c => c.Seccion)
            .ThenBy(c => c.IdMateriaNavigation.NombreMateria)
            .ToListAsync();

        return View(cursos);
    }

    // Consultar detalles
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var curso = await _context.Cursos
            .Include(c => c.IdMateriaNavigation)
            .Include(c => c.Profesore)
            .FirstOrDefaultAsync(c => c.IdCurso == id);

        if (curso == null)
        {
            return NotFound();
        }

        return View(curso);
    }

    // Mostrar formulario de registro
    public async Task<IActionResult> Create()
    {
        await CargarListas();

        return View(new CursoViewModel());
    }

    // Registrar curso
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CursoViewModel modelo)
    {
        LimpiarDatos(modelo);

        await ValidarCurso(modelo);

        if (!ModelState.IsValid)
        {
            await CargarListas(
                modelo.IdMateria,
                modelo.IdProfesor,
                modelo.Grado);

            return View(modelo);
        }

        var curso = new Curso
        {
            IdMateria = modelo.IdMateria,
            Grado = modelo.Grado,
            Seccion = modelo.Seccion,
            IdProfesor = modelo.IdProfesor
        };

        _context.Cursos.Add(curso);

        try
        {
            await _context.SaveChangesAsync();

            TempData["Mensaje"] =
                "Curso registrado correctamente.";
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("",
                "No fue posible registrar el curso.");

            await CargarListas(
                modelo.IdMateria,
                modelo.IdProfesor,
                modelo.Grado);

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

        var curso = await _context.Cursos.FindAsync(id);

        if (curso == null)
        {
            return NotFound();
        }

        var modelo = new CursoViewModel
        {
            IdCurso = curso.IdCurso,
            IdMateria = curso.IdMateria,
            Grado = curso.Grado,
            Seccion = curso.Seccion,
            IdProfesor = curso.IdProfesor
        };

        await CargarListas(
            curso.IdMateria,
            curso.IdProfesor,
            curso.Grado);

        return View(modelo);
    }

    // Actualizar curso
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id, CursoViewModel modelo)
    {
        if (id != modelo.IdCurso)
        {
            return NotFound();
        }

        var curso = await _context.Cursos
            .Include(c => c.Matriculas)
            .FirstOrDefaultAsync(c => c.IdCurso == id);

        if (curso == null)
        {
            return NotFound();
        }

        LimpiarDatos(modelo);

        await ValidarCurso(modelo, id);

        if (curso.Matriculas.Any())
        {
            if (curso.IdMateria != modelo.IdMateria)
            {
                ModelState.AddModelError("IdMateria",
                    "No puede cambiar la materia de un curso con estudiantes matriculados.");
            }

            if (curso.Grado != modelo.Grado)
            {
                ModelState.AddModelError("Grado",
                    "No puede cambiar el grado de un curso con estudiantes matriculados.");
            }

            if (curso.Seccion != modelo.Seccion)
            {
                ModelState.AddModelError("Seccion",
                    "No puede cambiar la sección de un curso con estudiantes matriculados.");
            }
        }

        if (!ModelState.IsValid)
        {
            await CargarListas(
                modelo.IdMateria,
                modelo.IdProfesor,
                modelo.Grado);

            return View(modelo);
        }

        curso.IdMateria = modelo.IdMateria;
        curso.Grado = modelo.Grado;
        curso.Seccion = modelo.Seccion;
        curso.IdProfesor = modelo.IdProfesor;

        try
        {
            await _context.SaveChangesAsync();

            TempData["Mensaje"] =
                "Curso actualizado correctamente.";
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("",
                "No fue posible actualizar el curso.");

            await CargarListas(
                modelo.IdMateria,
                modelo.IdProfesor,
                modelo.Grado);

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

        var curso = await _context.Cursos
            .Include(c => c.IdMateriaNavigation)
            .Include(c => c.Profesore)
            .FirstOrDefaultAsync(c => c.IdCurso == id);

        if (curso == null)
        {
            return NotFound();
        }

        return View(curso);
    }

    // Eliminar curso
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var curso = await _context.Cursos
            .Include(c => c.Matriculas)
            .FirstOrDefaultAsync(c => c.IdCurso == id);

        if (curso == null)
        {
            return NotFound();
        }

        if (curso.Matriculas.Any())
        {
            TempData["Error"] =
                "No puede eliminar un curso que tenga estudiantes matriculados.";

            return RedirectToAction(nameof(Index));
        }

        _context.Cursos.Remove(curso);

        try
        {
            await _context.SaveChangesAsync();

            TempData["Mensaje"] =
                "Curso eliminado correctamente.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] =
                "No fue posible eliminar el curso.";
        }

        return RedirectToAction(nameof(Index));
    }

    // Obtener profesores según la materia seleccionada
    [HttpGet]
    public async Task<IActionResult> ObtenerProfesores(int idMateria)
    {
        var profesores = await _context.Profesores
            .Where(p => p.IdMateria == idMateria)
            .OrderBy(p => p.Nombre)
            .ThenBy(p => p.Apellido)
            .Select(p => new
            {
                idProfesor = p.IdProfesor,
                nombreCompleto = p.Nombre + " " + p.Apellido
            })
            .ToListAsync();

        return Json(profesores);
    }

    // Cargar listas de selección
    private async Task CargarListas(
        int? materiaSeleccionada = null,
        int? profesorSeleccionado = null,
        int? gradoSeleccionado = null)
    {
        var materias = await _context.Materias
            .OrderBy(m => m.NombreMateria)
            .ToListAsync();

        var profesores = await _context.Profesores
            .Where(p => p.IdMateria == materiaSeleccionada)
            .OrderBy(p => p.Nombre)
            .ThenBy(p => p.Apellido)
            .Select(p => new
            {
                p.IdProfesor,
                NombreCompleto = p.Nombre + " " + p.Apellido
            })
            .ToListAsync();

        var grados = new[]
        {
            new { Valor = 1, Nombre = "Primero" },
            new { Valor = 2, Nombre = "Segundo" },
            new { Valor = 3, Nombre = "Tercero" },
            new { Valor = 4, Nombre = "Cuarto" },
            new { Valor = 5, Nombre = "Quinto" },
            new { Valor = 6, Nombre = "Sexto" }
        };

        ViewBag.IdMateria = new SelectList(
            materias,
            "IdMateria",
            "NombreMateria",
            materiaSeleccionada);

        ViewBag.IdProfesor = new SelectList(
            profesores,
            "IdProfesor",
            "NombreCompleto",
            profesorSeleccionado);

        ViewBag.Grado = new SelectList(
            grados,
            "Valor",
            "Nombre",
            gradoSeleccionado);
    }

    // Limpiar información
    private void LimpiarDatos(CursoViewModel modelo)
    {
        modelo.Seccion = modelo.Seccion?
            .Trim()
            .ToUpperInvariant() ?? string.Empty;
    }

    // Validar información del curso
    private async Task ValidarCurso(
        CursoViewModel modelo,
        int? idCurso = null)
    {
        if (string.IsNullOrWhiteSpace(modelo.Seccion))
        {
            ModelState.AddModelError("Seccion",
                "Ingrese la sección.");
        }

        var materiaValida = await _context.Materias
            .AnyAsync(m => m.IdMateria == modelo.IdMateria);

        if (!materiaValida)
        {
            ModelState.AddModelError("IdMateria",
                "Seleccione una materia válida.");
        }

        var profesorValido = await _context.Profesores
            .AnyAsync(p =>
                p.IdProfesor == modelo.IdProfesor &&
                p.IdMateria == modelo.IdMateria);

        if (!profesorValido)
        {
            ModelState.AddModelError("IdProfesor",
                "Seleccione un profesor que imparta la materia seleccionada.");
        }

        var cursoExiste = await _context.Cursos
            .AnyAsync(c =>
                c.IdMateria == modelo.IdMateria &&
                c.Grado == modelo.Grado &&
                c.Seccion == modelo.Seccion &&
                c.IdCurso != idCurso);

        if (cursoExiste)
        {
            ModelState.AddModelError("",
                "Ya existe un curso con la misma materia, grado y sección.");
        }
    }
}