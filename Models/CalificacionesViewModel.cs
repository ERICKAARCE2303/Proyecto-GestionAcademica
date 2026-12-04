namespace SistemaGestionAcademica.Models;

public class CalificacionesViewModel
{
    public int IdMatricula { get; set; }

    public int IdCurso { get; set; }

    public string NombreEstudiante { get; set; } = string.Empty;

    public string Cedula { get; set; } = string.Empty;

    public string NombreMateria { get; set; } = string.Empty;

    public int Grado { get; set; }

    public string Seccion { get; set; } = string.Empty;

    public List<ActividadCalificacionViewModel> Actividades
    { get; set; } = new();

    public decimal PorcentajeAcumulado =>
        Actividades.Sum(a => a.PorcentajeGanado);

    public decimal NotaFinal =>
        Math.Round(PorcentajeAcumulado, 2);
}