using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SistemaGestionAcademica.Models;

namespace SistemaGestionAcademica.Controllers;

[Authorize(Roles = "Administrador,Profesor,Estudiante")]
public class HomeController : Controller
{
    private readonly AcademicoContext _context;

    public HomeController(AcademicoContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        if (User.IsInRole("Administrador"))
        {
            ViewBag.TotalEstudiantes =
                _context.Set<Estudiante>().Count();

            ViewBag.TotalProfesores =
                _context.Set<Profesore>().Count();

            ViewBag.TotalCursos =
                _context.Set<Curso>().Count();

            ViewBag.TotalMatriculas =
                _context.Set<Matricula>().Count();
        }

        return View();
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0,
        Location = ResponseCacheLocation.None,
        NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id
                ?? HttpContext.TraceIdentifier
        });
    }
}