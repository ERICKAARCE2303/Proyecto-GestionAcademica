using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaGestionAcademica.Models;
using System.Security.Claims;

namespace SistemaGestionAcademica.Controllers;

[Authorize(Roles = "Estudiante")]
public class EstudianteController : Controller
{
    private readonly AcademicoContext _context;

    public EstudianteController(AcademicoContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> MisCalificaciones()
    {
        var idUsuario = ObtenerIdUsuario();

        if (idUsuario == 0)
        {
            return Forbid();
        }

        var estudiante = await _context.Estudiantes
            .AsNoTracking()
            .Include(e => e.Matriculas)
                .ThenInclude(m => m.IdCursoNavigation)
                    .ThenInclude(c => c.IdMateriaNavigation)
            .Include(e => e.Matriculas)
                .ThenInclude(m => m.IdCursoNavigation)
                    .ThenInclude(c => c.Profesore)
            .Include(e => e.Matriculas)
                .ThenInclude(m => m.Calificaciones)
            .FirstOrDefaultAsync(e =>
                e.IdUsuario == idUsuario);

        if (estudiante == null)
        {
            return Forbid();
        }

        return View(estudiante);
    }

    [HttpGet]
    public async Task<IActionResult> DetalleCalificaciones(int id)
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
                m.IdEstudianteNavigation.IdUsuario == idUsuario);

        if (matricula == null)
        {
            return NotFound();
        }

        var curso = matricula.IdCursoNavigation;
        var estudiante = matricula.IdEstudianteNavigation;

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

                    Actividad = calificacion.Actividad,

                    Porcentaje = ObtenerPorcentajeActividad(
                        curso,
                        calificacion.Actividad),

                    Nota = calificacion.Nota,

                    Anotacion = calificacion.Anotacion
                });
        }

        return View(modelo);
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