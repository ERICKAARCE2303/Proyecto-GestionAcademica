using System.ComponentModel.DataAnnotations;

namespace SistemaGestionAcademica.Models;

public class MatriculaViewModel
{
    public int IdMatricula { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un estudiante.")]
    [Display(Name = "Estudiante")]
    public int IdEstudiante { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un curso.")]
    [Display(Name = "Curso")]
    public int IdCurso { get; set; }
}