using System.ComponentModel.DataAnnotations;

namespace SistemaGestionAcademica.Models;

public class CursoViewModel
{
    public int IdCurso { get; set; }

    [Range(1, int.MaxValue,
        ErrorMessage = "Seleccione una materia.")]
    [Display(Name = "Materia")]
    public int IdMateria { get; set; }

    [Range(1, 6,
        ErrorMessage = "Seleccione un grado de primero a sexto.")]
    [Display(Name = "Grado")]
    public int Grado { get; set; }

    [Required(ErrorMessage = "Ingrese la sección.")]
    [StringLength(10,
        ErrorMessage = "La sección no puede superar los 10 caracteres.")]
    [Display(Name = "Sección")]
    public string Seccion { get; set; } = string.Empty;

    [Range(1, int.MaxValue,
        ErrorMessage = "Seleccione un profesor.")]
    [Display(Name = "Profesor encargado")]
    public int IdProfesor { get; set; }
}