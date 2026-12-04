using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaGestionAcademica.Models;
using System.Security.Claims;

namespace SistemaGestionAcademica.Controllers;

[Authorize(Roles = "Profesor")]
public class ProfesorController : Controller
{
    private readonly AcademicoContext _context;

    public ProfesorController(AcademicoContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> MisCursos()
    {
        var idUsuario = ObtenerIdUsuario();

        if (idUsuario == 0)
        {
            return Forbid();
        }

        var profesor = await _context.Profesores
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.IdUsuario == idUsuario);

        if (profesor == null)
        {
            return Forbid();
        }

        var cursos = await _context.Cursos
            .AsNoTracking()
            .Include(c => c.IdMateriaNavigation)
            .Include(c => c.Matriculas)
            .Where(c => c.IdProfesor == profesor.IdProfesor)
            .OrderBy(c => c.Grado)
            .ThenBy(c => c.Seccion)
            .ToListAsync();

        ViewBag.NombreProfesor =
            profesor.Nombre + " " + profesor.Apellido;

        return View(cursos);
    }

    [HttpGet]
    public async Task<IActionResult> ConfigurarPorcentajes(int id)
    {
        var idUsuario = ObtenerIdUsuario();

        var curso = await _context.Cursos
            .AsNoTracking()
            .Include(c => c.IdMateriaNavigation)
            .FirstOrDefaultAsync(c =>
                c.IdCurso == id &&
                c.Profesore.IdUsuario == idUsuario);

        if (curso == null)
        {
            return NotFound();
        }

        var tieneCalificaciones = await _context.Calificaciones
            .AnyAsync(c =>
                c.IdMatriculaNavigation.IdCurso == id &&
                c.Nota.HasValue);

        var modelo = new PorcentajesViewModel
        {
            IdCurso = curso.IdCurso,
            NombreMateria =
                curso.IdMateriaNavigation.NombreMateria,
            Grado = curso.Grado,
            Seccion = curso.Seccion,
            PorcentajeTareas = curso.PorcentajeTareas,
            PorcentajeExamenes = curso.PorcentajeExamenes,
            PorcentajeExposiciones = curso.PorcentajeExposiciones,
            PorcentajeProyecto = curso.PorcentajeProyecto,
            TieneCalificaciones = tieneCalificaciones
        };

        return View(modelo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfigurarPorcentajes(
        int id,
        PorcentajesViewModel modelo)
    {
        if (id != modelo.IdCurso)
        {
            return BadRequest();
        }

        var idUsuario = ObtenerIdUsuario();

        await using var transaccion =
            await _context.Database.BeginTransactionAsync(
                System.Data.IsolationLevel.Serializable);

        var curso = await _context.Cursos
            .Include(c => c.IdMateriaNavigation)
            .FirstOrDefaultAsync(c =>
                c.IdCurso == id &&
                c.Profesore.IdUsuario == idUsuario);

        if (curso == null)
        {
            return NotFound();
        }

        var tieneCalificaciones = await _context.Calificaciones
            .AnyAsync(c =>
                c.IdMatriculaNavigation.IdCurso == id &&
                c.Nota.HasValue);

        if (tieneCalificaciones)
        {
            TempData["Error"] =
                "No se pueden modificar los porcentajes porque el curso ya tiene calificaciones registradas.";

            return RedirectToAction(nameof(MisCursos));
        }

        modelo.NombreMateria =
            curso.IdMateriaNavigation.NombreMateria;

        modelo.Grado = curso.Grado;
        modelo.Seccion = curso.Seccion;
        modelo.TieneCalificaciones = tieneCalificaciones;

        ModelState.Remove(nameof(modelo.NombreMateria));
        ModelState.Remove(nameof(modelo.Grado));
        ModelState.Remove(nameof(modelo.Seccion));
        ModelState.Remove(nameof(modelo.TieneCalificaciones));

        decimal total =
            modelo.PorcentajeTareas +
            modelo.PorcentajeExamenes +
            modelo.PorcentajeExposiciones +
            modelo.PorcentajeProyecto;

        if (total != 100m)
        {
            ModelState.AddModelError(
                string.Empty,
                "La suma de los porcentajes debe ser exactamente 100%.");
        }

        decimal[] porcentajes =
        {
            modelo.PorcentajeTareas,
            modelo.PorcentajeExamenes,
            modelo.PorcentajeExposiciones,
            modelo.PorcentajeProyecto
        };

        if (porcentajes.Any(p => decimal.Round(p, 2) != p))
        {
            ModelState.AddModelError(
                string.Empty,
                "Los porcentajes pueden tener un máximo de dos decimales.");
        }

        if (!ModelState.IsValid)
        {
            return View(modelo);
        }

        curso.PorcentajeTareas =
            modelo.PorcentajeTareas;

        curso.PorcentajeExamenes =
            modelo.PorcentajeExamenes;

        curso.PorcentajeExposiciones =
            modelo.PorcentajeExposiciones;

        curso.PorcentajeProyecto =
            modelo.PorcentajeProyecto;

        try
        {
            await _context.SaveChangesAsync();
            await transaccion.CommitAsync();

            TempData["Mensaje"] =
                "Porcentajes actualizados correctamente.";

            return RedirectToAction(nameof(MisCursos));
        }
        catch (DbUpdateException)
        {
            await transaccion.RollbackAsync();

            ModelState.AddModelError(
                string.Empty,
                "No fue posible guardar los porcentajes.");

            return View(modelo);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Estudiantes(
    int id,
    string? buscar)
    {
        var idUsuario = ObtenerIdUsuario();

        var curso = await _context.Cursos
            .AsNoTracking()
            .Include(c => c.IdMateriaNavigation)
            .FirstOrDefaultAsync(c =>
                c.IdCurso == id &&
                c.Profesore.IdUsuario == idUsuario);

        if (curso == null)
        {
            return NotFound();
        }

        var consulta = _context.Matriculas
            .AsNoTracking()
            .Include(m => m.IdEstudianteNavigation)
            .Where(m => m.IdCurso == id);

        ViewBag.TotalEstudiantes =
            await consulta.CountAsync();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            buscar = buscar.Trim();

            consulta = consulta.Where(m =>
                m.IdEstudianteNavigation.Cedula.Contains(buscar) ||
                (m.IdEstudianteNavigation.Nombre + " " +
                 m.IdEstudianteNavigation.Apellido).Contains(buscar));
        }

        var matriculas = await consulta
            .OrderBy(m => m.IdEstudianteNavigation.Apellido)
            .ThenBy(m => m.IdEstudianteNavigation.Nombre)
            .ToListAsync();

        ViewBag.IdCurso = curso.IdCurso;
        ViewBag.NombreMateria =
            curso.IdMateriaNavigation.NombreMateria;
        ViewBag.Grado = curso.Grado;
        ViewBag.Seccion = curso.Seccion;
        ViewBag.Buscar = buscar;

        return View(matriculas);
    }

    [HttpGet]
    public async Task<IActionResult> Calificaciones(int id)
    {
        var idUsuario = ObtenerIdUsuario();

        var matricula = await _context.Matriculas
            .AsNoTracking()
            .Include(m => m.IdEstudianteNavigation)
            .Include(m => m.IdCursoNavigation)
                .ThenInclude(c => c.IdMateriaNavigation)
            .Include(m => m.Calificaciones)
            .FirstOrDefaultAsync(m =>
                m.IdMatricula == id &&
                m.IdCursoNavigation.Profesore.IdUsuario == idUsuario);

        if (matricula == null)
        {
            return NotFound();
        }

        var modelo = ConstruirModeloCalificaciones(matricula);

        return View(modelo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Calificaciones(
    int id,
    CalificacionesViewModel modelo)
    {
        if (id != modelo.IdMatricula)
        {
            return BadRequest();
        }

        var idUsuario = ObtenerIdUsuario();

        await using var transaccion =
            await _context.Database.BeginTransactionAsync(
                System.Data.IsolationLevel.Serializable);

        var matricula = await _context.Matriculas
            .Include(m => m.IdEstudianteNavigation)
            .Include(m => m.IdCursoNavigation)
                .ThenInclude(c => c.IdMateriaNavigation)
            .Include(m => m.Calificaciones)
            .FirstOrDefaultAsync(m =>
                m.IdMatricula == id &&
                m.IdCursoNavigation.Profesore.IdUsuario == idUsuario);

        if (matricula == null)
        {
            return NotFound();
        }

        var modeloCompleto =
            ConstruirModeloCalificaciones(matricula);

        ModelState.Remove(nameof(modelo.NombreEstudiante));
        ModelState.Remove(nameof(modelo.Cedula));
        ModelState.Remove(nameof(modelo.NombreMateria));
        ModelState.Remove(nameof(modelo.Grado));
        ModelState.Remove(nameof(modelo.Seccion));
        ModelState.Remove(nameof(modelo.IdCurso));

        var actividadesEnviadas = modelo.Actividades;

        if (actividadesEnviadas == null ||
            actividadesEnviadas.Count != modeloCompleto.Actividades.Count ||
            actividadesEnviadas.Select(a => a.IdCalificacion)
                .Distinct().Count() != actividadesEnviadas.Count)
        {
            return BadRequest();
        }

        for (int i = 0; i < modeloCompleto.Actividades.Count; i++)
        {
            var actividad = modeloCompleto.Actividades[i];
            var enviada = actividadesEnviadas[i];

            if (actividad.IdCalificacion != enviada.IdCalificacion)
            {
                return BadRequest();
            }

            ModelState.Remove($"Actividades[{i}].Actividad");
            ModelState.Remove($"Actividades[{i}].Porcentaje");

            if (!actividad.Habilitada)
            {
                if (enviada.Nota.HasValue ||
                    !string.IsNullOrWhiteSpace(enviada.Anotacion))
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "No se pueden modificar actividades deshabilitadas.");
                }

                continue;
            }

            if (enviada.Nota.HasValue)
            {
                if (enviada.Nota.Value < 0 ||
                    enviada.Nota.Value > 100)
                {
                    ModelState.AddModelError(
                        $"Actividades[{i}].Nota",
                        "La nota debe estar entre 0 y 100.");
                }

                if (decimal.Round(enviada.Nota.Value, 2)
                    != enviada.Nota.Value)
                {
                    ModelState.AddModelError(
                        $"Actividades[{i}].Nota",
                        "La nota puede tener un máximo de dos decimales.");
                }
            }

            actividad.Nota = enviada.Nota;

            actividad.Anotacion =
                string.IsNullOrWhiteSpace(enviada.Anotacion)
                    ? null
                    : enviada.Anotacion.Trim();
        }

        if (!ModelState.IsValid)
        {
            await transaccion.RollbackAsync();

            return View(modeloCompleto);
        }

        foreach (var actividad in modeloCompleto.Actividades)
        {
            if (!actividad.Habilitada)
            {
                continue;
            }

            var calificacion = matricula.Calificaciones
                .First(c =>
                    c.IdCalificacion == actividad.IdCalificacion);

            calificacion.Nota = actividad.Nota;
            calificacion.Anotacion = actividad.Anotacion;
        }

        try
        {
            await _context.SaveChangesAsync();
            await transaccion.CommitAsync();

            TempData["Mensaje"] =
                "Calificaciones y anotaciones guardadas correctamente.";

            return RedirectToAction(
                nameof(Calificaciones),
                new { id = matricula.IdMatricula });
        }
        catch (DbUpdateException)
        {
            await transaccion.RollbackAsync();

            ModelState.AddModelError(
                string.Empty,
                "No fue posible guardar las calificaciones.");

            return View(modeloCompleto);
        }
    }

    private CalificacionesViewModel ConstruirModeloCalificaciones(
    Matricula matricula)
    {
        var curso = matricula.IdCursoNavigation;
        var estudiante = matricula.IdEstudianteNavigation;

        string[] ordenActividades =
        {
        "Tarea 1",
        "Tarea 2",
        "Examen 1",
        "Examen 2",
        "Exposición 1",
        "Exposición 2",
        "Proyecto"
    };

        var modelo = new CalificacionesViewModel
        {
            IdMatricula = matricula.IdMatricula,
            IdCurso = curso.IdCurso,
            NombreEstudiante =
                estudiante.Nombre + " " + estudiante.Apellido,
            Cedula = estudiante.Cedula,
            NombreMateria =
                curso.IdMateriaNavigation.NombreMateria,
            Grado = curso.Grado,
            Seccion = curso.Seccion
        };

        foreach (var nombreActividad in ordenActividades)
        {
            var calificacion = matricula.Calificaciones
                .FirstOrDefault(c =>
                    c.Actividad == nombreActividad);

            if (calificacion == null)
            {
                continue;
            }

            modelo.Actividades.Add(
                new ActividadCalificacionViewModel
                {
                    IdCalificacion =
                        calificacion.IdCalificacion,

                    Actividad =
                        calificacion.Actividad,

                    Porcentaje =
                        ObtenerPorcentajeActividad(
                            curso,
                            calificacion.Actividad),

                    Nota = calificacion.Nota,

                    Anotacion = calificacion.Anotacion
                });
        }

        return modelo;
    }

    private decimal ObtenerPorcentajeActividad(
    Curso curso,
    string actividad)
    {
        return actividad switch
        {
            "Tarea 1" => curso.PorcentajeTareas / 2m,
            "Tarea 2" => curso.PorcentajeTareas / 2m,

            "Examen 1" => curso.PorcentajeExamenes / 2m,
            "Examen 2" => curso.PorcentajeExamenes / 2m,

            "Exposición 1" =>
                curso.PorcentajeExposiciones / 2m,

            "Exposición 2" =>
                curso.PorcentajeExposiciones / 2m,

            "Proyecto" => curso.PorcentajeProyecto,

            _ => 0m
        };
    }

    private int ObtenerIdUsuario()
    {
        var identificador = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        return int.TryParse(identificador, out int idUsuario)
            ? idUsuario
            : 0;
    }
}