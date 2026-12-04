using System.ComponentModel.DataAnnotations;

namespace SistemaGestionAcademica.Models;

public class ActividadCalificacionViewModel
{
    public int IdCalificacion { get; set; }

    public string Actividad { get; set; } = string.Empty;

    public decimal Porcentaje { get; set; }

    [Range(0, 100,
        ErrorMessage = "La nota debe estar entre 0 y 100.")]
    public decimal? Nota { get; set; }

    [StringLength(500,
        ErrorMessage = "La anotación no puede superar los 500 caracteres.")]
    public string? Anotacion { get; set; }

    public decimal PorcentajeGanado =>
        (Nota ?? 0m) * Porcentaje / 100m;

    public bool Habilitada => Porcentaje > 0m;
}