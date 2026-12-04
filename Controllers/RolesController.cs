using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using SistemaGestionAcademica.Models;

namespace SistemaGestionAcademica.Controllers;

[Authorize(Roles = "Administrador")]
public class RolesController : Controller
{
    private readonly AcademicoContext _context;

    public RolesController(AcademicoContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Roles
            .OrderBy(r => r.IdRol)
            .ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var role = await _context.Roles
            .FirstOrDefaultAsync(r => r.IdRol == id);

        if (role == null)
        {
            return NotFound();
        }

        return View(role);
    }
}