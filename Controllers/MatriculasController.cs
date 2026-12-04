using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SistemaGestionAcademica.Models;

namespace SistemaGestionAcademica.Controllers;

[Authorize(Roles = "Administrador")]
public class MatriculasController : Controller
{
    private readonly AcademicoContext _context;

    public MatriculasController(AcademicoContext context)
    {
        _context = context;
    }

    private static readonly string[] Actividades =
    {
        "Tarea 1",
        "Tarea 2",
        "Examen 1",
        "Examen 2",
        "Exposición 1",
        "Exposición 2",
        "Proyecto"
    };

    public async Task<IActionResult> Index(
    int? grado,
    string? seccion,
    string? buscar,
    int pagina = 1)
    {
        const int cantidad = 20;

        var consulta = _context.Estudiantes
            .AsNoTracking()
            .AsQueryable();

        ViewBag.Conteos = await _context.Estudiantes
            .Where(e => e.Matriculas.Any())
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
            .Include(e => e.Matriculas)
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
    public async Task<IActionResult> MatriculasEstudiante(int id)
    {
        var estudiante = await _context.Estudiantes
            .Include(e => e.Matriculas)
                .ThenInclude(m => m.IdCursoNavigation)
                    .ThenInclude(c => c.IdMateriaNavigation)
            .Include(e => e.Matriculas)
                .ThenInclude(m => m.IdCursoNavigation)
                    .ThenInclude(c => c.Profesore)
            .FirstOrDefaultAsync(e => e.IdEstudiante == id);

        if (estudiante == null)
        {
            return NotFound();
        }

        return View(estudiante);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var matricula = await _context.Matriculas
            .Include(m => m.IdEstudianteNavigation)
            .Include(m => m.IdCursoNavigation)
                .ThenInclude(c => c.IdMateriaNavigation)
            .Include(m => m.IdCursoNavigation)
                .ThenInclude(c => c.Profesore)
            .FirstOrDefaultAsync(m => m.IdMatricula == id);

        if (matricula == null)
        {
            return NotFound();
        }

        return View(matricula);
    }

    public async Task<IActionResult> Create(int? idEstudiante)
    {
        var modelo = new MatriculaViewModel
        {
            IdEstudiante = idEstudiante ?? 0
        };

        await CargarListas(modelo.IdEstudiante);

        return View(modelo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        MatriculaViewModel modelo)
    {
        await ValidarMatricula(modelo);

        if (!ModelState.IsValid)
        {
            await CargarListas(
                modelo.IdEstudiante,
                modelo.IdCurso);

            return View(modelo);
        }

        var matricula = new Matricula
        {
            IdEstudiante = modelo.IdEstudiante,
            IdCurso = modelo.IdCurso
        };

        foreach (var actividad in Actividades)
        {
            matricula.Calificaciones.Add(new Calificacione
            {
                Actividad = actividad,
                Nota = null,
                Anotacion = null
            });
        }

        try
        {
            _context.Matriculas.Add(matricula);

            await _context.SaveChangesAsync();

            TempData["Mensaje"] =
                "Matrícula registrada correctamente.";

            return RedirectToAction(
                nameof(MatriculasEstudiante),
                new { id = matricula.IdEstudiante });
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(
                string.Empty,
                "No fue posible registrar la matrícula.");
        }

        await CargarListas(
            modelo.IdEstudiante,
            modelo.IdCurso);

        return View(modelo);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var matricula = await _context.Matriculas
            .Include(m => m.Calificaciones)
            .FirstOrDefaultAsync(m => m.IdMatricula == id);

        if (matricula == null)
        {
            return NotFound();
        }

        if (TieneEvaluaciones(matricula))
        {
            TempData["Error"] =
                "No se puede modificar una matrícula que contiene notas o anotaciones.";

            return RedirectToAction(
                nameof(MatriculasEstudiante),
                new { id = matricula.IdEstudiante });
        }

        var modelo = new MatriculaViewModel
        {
            IdMatricula = matricula.IdMatricula,
            IdEstudiante = matricula.IdEstudiante,
            IdCurso = matricula.IdCurso
        };

        await CargarListas(
            modelo.IdEstudiante,
            modelo.IdCurso);

        return View(modelo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id, MatriculaViewModel modelo)
    {
        if (id != modelo.IdMatricula)
        {
            return NotFound();
        }

        var matricula = await _context.Matriculas
            .Include(m => m.Calificaciones)
            .FirstOrDefaultAsync(m => m.IdMatricula == id);

        if (matricula == null)
        {
            return NotFound();
        }

        if (TieneEvaluaciones(matricula))
        {
            TempData["Error"] =
                "No se puede modificar una matrícula que contiene notas o anotaciones.";

            return RedirectToAction(nameof(Index));
        }

        await ValidarMatricula(modelo, id);

        if (!ModelState.IsValid)
        {
            await CargarListas(
                modelo.IdEstudiante,
                modelo.IdCurso);

            return View(modelo);
        }

        matricula.IdEstudiante = modelo.IdEstudiante;
        matricula.IdCurso = modelo.IdCurso;

        try
        {
            await _context.SaveChangesAsync();

            TempData["Mensaje"] =
                "Matrícula actualizada correctamente.";

            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(
                string.Empty,
                "No fue posible actualizar la matrícula.");
        }

        await CargarListas(
            modelo.IdEstudiante,
            modelo.IdCurso);

        return View(modelo);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var matricula = await _context.Matriculas
            .Include(m => m.IdEstudianteNavigation)
            .Include(m => m.IdCursoNavigation)
                .ThenInclude(c => c.IdMateriaNavigation)
            .Include(m => m.Calificaciones)
            .FirstOrDefaultAsync(m => m.IdMatricula == id);

        if (matricula == null)
        {
            return NotFound();
        }

        return View(matricula);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var matricula = await _context.Matriculas
            .FindAsync(id);

        if (matricula == null)
        {
            return NotFound();
        }

        try
        {
            _context.Matriculas.Remove(matricula);

            await _context.SaveChangesAsync();

            TempData["Mensaje"] =
                "Matrícula eliminada correctamente.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] =
                "No fue posible eliminar la matrícula.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task CargarListas(
    int? estudianteSeleccionado = null,
    int? cursoSeleccionado = null)
    {
        var estudiantes = await _context.Estudiantes
            .OrderBy(e => e.Grado)
            .ThenBy(e => e.Seccion)
            .ThenBy(e => e.Nombre)
            .ThenBy(e => e.Apellido)
            .Select(e => new
            {
                e.IdEstudiante,
                NombreCompleto =
                    e.Nombre + " " + e.Apellido +
                    " - " + e.Grado + "° " + e.Seccion +
                    " - " + e.Cedula
            })
            .ToListAsync();

        var cursos = await _context.Cursos
            .Where(c => _context.Estudiantes.Any(e =>
                e.IdEstudiante == estudianteSeleccionado &&
                e.Grado == c.Grado &&
                e.Seccion == c.Seccion))
            .OrderBy(c => c.IdMateriaNavigation.NombreMateria)
            .Select(c => new
            {
                c.IdCurso,
                NombreCurso =
                    c.IdMateriaNavigation.NombreMateria +
                    " - " + c.Grado + "° " + c.Seccion
            })
            .ToListAsync();

        ViewBag.IdEstudiante = new SelectList(
            estudiantes,
            "IdEstudiante",
            "NombreCompleto",
            estudianteSeleccionado);

        ViewBag.IdCurso = new SelectList(
            cursos,
            "IdCurso",
            "NombreCurso",
            cursoSeleccionado);
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerCursos(int idEstudiante)
    {
        var cursos = await _context.Cursos
            .Where(c => _context.Estudiantes.Any(e =>
                e.IdEstudiante == idEstudiante &&
                e.Grado == c.Grado &&
                e.Seccion == c.Seccion))
            .OrderBy(c => c.IdMateriaNavigation.NombreMateria)
            .Select(c => new
            {
                idCurso = c.IdCurso,

                nombreCurso =
                    c.IdMateriaNavigation.NombreMateria +
                    " - " + c.Grado + "° " + c.Seccion
            })
            .ToListAsync();

        return Json(cursos);
    }

    private async Task ValidarMatricula(
    MatriculaViewModel modelo,
    int? idMatricula = null)
    {
        var estudiante = await _context.Estudiantes
            .FindAsync(modelo.IdEstudiante);

        var curso = await _context.Cursos
            .FindAsync(modelo.IdCurso);

        if (estudiante == null)
        {
            ModelState.AddModelError(
                nameof(modelo.IdEstudiante),
                "Seleccione un estudiante válido.");
        }

        if (curso == null)
        {
            ModelState.AddModelError(
                nameof(modelo.IdCurso),
                "Seleccione un curso válido.");
        }

        if (estudiante != null && curso != null)
        {
            if (estudiante.Grado != curso.Grado ||
                !string.Equals(
                    estudiante.Seccion,
                    curso.Seccion,
                    StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError(
                    nameof(modelo.IdCurso),
                    "El curso no corresponde al grado y sección del estudiante.");
            }
        }

        var existeMatricula = await _context.Matriculas
            .AnyAsync(m =>
                m.IdEstudiante == modelo.IdEstudiante &&
                m.IdCurso == modelo.IdCurso &&
                m.IdMatricula != idMatricula);

        if (existeMatricula)
        {
            ModelState.AddModelError(
                string.Empty,
                "El estudiante ya se encuentra matriculado en este curso.");
        }
    }

    private bool TieneEvaluaciones(Matricula matricula)
    {
        return matricula.Calificaciones.Any(c =>
            c.Nota.HasValue ||
            !string.IsNullOrWhiteSpace(c.Anotacion));
    }
}