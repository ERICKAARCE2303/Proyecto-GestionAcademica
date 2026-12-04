using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using SistemaGestionAcademica.Models;

namespace SistemaGestionAcademica.Controllers;

[Authorize(Roles = "Administrador")]
public class MateriasController : Controller
{
    private readonly AcademicoContext _context;

    public MateriasController(AcademicoContext context)
    {
        _context = context;
    }

    // Consultar materias
    public async Task<IActionResult> Index()
    {
        var materias = await _context.Materias
            .OrderBy(m => m.IdMateria)
            .ToListAsync();

        return View(materias);
    }

    // Consultar detalles
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var materia = await _context.Materias
            .FirstOrDefaultAsync(m => m.IdMateria == id);

        if (materia == null)
        {
            return NotFound();
        }

        return View(materia);
    }

    // Mostrar formulario de creación
    public IActionResult Create()
    {
        return View();
    }

    // Registrar materia
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("NombreMateria")] Materia materia)
    {
        materia.NombreMateria =
            materia.NombreMateria?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(materia.NombreMateria))
        {
            ModelState.AddModelError("NombreMateria",
                "Ingrese el nombre de la materia.");
        }

        if (await _context.Materias.AnyAsync(m =>
            m.NombreMateria == materia.NombreMateria))
        {
            ModelState.AddModelError("NombreMateria",
                "Esta materia ya se encuentra registrada.");
        }

        if (!ModelState.IsValid)
        {
            return View(materia);
        }

        _context.Materias.Add(materia);

        try
        {
            await _context.SaveChangesAsync();

            TempData["Mensaje"] =
                "Materia registrada correctamente.";
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("",
                "No fue posible registrar la materia.");

            return View(materia);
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

        var materia = await _context.Materias.FindAsync(id);

        if (materia == null)
        {
            return NotFound();
        }

        return View(materia);
    }

    // Actualizar materia
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("IdMateria,NombreMateria")] Materia modelo)
    {
        if (id != modelo.IdMateria)
        {
            return NotFound();
        }

        var materia = await _context.Materias.FindAsync(id);

        if (materia == null)
        {
            return NotFound();
        }

        modelo.NombreMateria =
            modelo.NombreMateria?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(modelo.NombreMateria))
        {
            ModelState.AddModelError("NombreMateria",
                "Ingrese el nombre de la materia.");
        }

        if (await _context.Materias.AnyAsync(m =>
            m.NombreMateria == modelo.NombreMateria &&
            m.IdMateria != id))
        {
            ModelState.AddModelError("NombreMateria",
                "Esta materia ya se encuentra registrada.");
        }

        if (!ModelState.IsValid)
        {
            return View(modelo);
        }

        materia.NombreMateria = modelo.NombreMateria;

        try
        {
            await _context.SaveChangesAsync();

            TempData["Mensaje"] =
                "Materia actualizada correctamente.";
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("",
                "No fue posible actualizar la materia.");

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

        var materia = await _context.Materias
            .FirstOrDefaultAsync(m => m.IdMateria == id);

        if (materia == null)
        {
            return NotFound();
        }

        return View(materia);
    }

    // Eliminar materia
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var materia = await _context.Materias
            .Include(m => m.Cursos)
            .Include(m => m.Profesores)
            .FirstOrDefaultAsync(m => m.IdMateria == id);

        if (materia == null)
        {
            return NotFound();
        }

        if (materia.Cursos.Any() ||
            materia.Profesores.Any())
        {
            TempData["Error"] =
                "No puede eliminar una materia asociada a profesores o cursos.";

            return RedirectToAction(nameof(Index));
        }

        _context.Materias.Remove(materia);

        try
        {
            await _context.SaveChangesAsync();

            TempData["Mensaje"] =
                "Materia eliminada correctamente.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] =
                "No fue posible eliminar la materia.";
        }

        return RedirectToAction(nameof(Index));
    }
}