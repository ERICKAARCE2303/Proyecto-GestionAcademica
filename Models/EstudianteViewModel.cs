using System.ComponentModel.DataAnnotations;

namespace SistemaGestionAcademica.Models;

public class EstudianteViewModel
{
    public int IdEstudiante { get; set; }

    [Required(ErrorMessage = "Ingrese la cédula.")]
    [StringLength(20, ErrorMessage = "Máximo 20 caracteres.")]
    [Display(Name = "Cédula")]
    public string Cedula { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingrese el nombre.")]
    [StringLength(100, ErrorMessage = "Máximo 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingrese los apellidos.")]
    [StringLength(100, ErrorMessage = "Máximo 100 caracteres.")]
    [Display(Name = "Apellidos")]
    public string Apellido { get; set; } = string.Empty;

    [Range(1, int.MaxValue,
        ErrorMessage = "Seleccione una cuenta de usuario.")]
    [Display(Name = "Cuenta de usuario")]
    public int IdUsuario { get; set; }

    [Range(1, 6, ErrorMessage = "Seleccione un grado válido.")]
    public int Grado { get; set; }

    [Required(ErrorMessage = "Ingrese la sección.")]
    [StringLength(10, ErrorMessage = "Máximo 10 caracteres.")]
    [Display(Name = "Sección")]
    public string Seccion { get; set; } = string.Empty;
}