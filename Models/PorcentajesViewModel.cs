using System.ComponentModel.DataAnnotations;

namespace SistemaGestionAcademica.Models;

public class PorcentajesViewModel
{
    public int IdCurso { get; set; }

    public string NombreMateria { get; set; } = string.Empty;

    public int Grado { get; set; }

    public string Seccion { get; set; } = string.Empty;

    public bool TieneCalificaciones { get; set; }

    [Range(0, 100,
        ErrorMessage = "El porcentaje debe estar entre 0 y 100.")]
    [Display(Name = "Porcentaje de tareas")]
    public decimal PorcentajeTareas { get; set; }

    [Range(0, 100,
        ErrorMessage = "El porcentaje debe estar entre 0 y 100.")]
    [Display(Name = "Porcentaje de exámenes")]
    public decimal PorcentajeExamenes { get; set; }

    [Range(0, 100,
        ErrorMessage = "El porcentaje debe estar entre 0 y 100.")]
    [Display(Name = "Porcentaje de exposiciones")]
    public decimal PorcentajeExposiciones { get; set; }

    [Range(0, 100,
        ErrorMessage = "El porcentaje debe estar entre 0 y 100.")]
    [Display(Name = "Porcentaje del proyecto")]
    public decimal PorcentajeProyecto { get; set; }
}