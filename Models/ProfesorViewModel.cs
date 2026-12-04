using System.ComponentModel.DataAnnotations;

namespace SistemaGestionAcademica.Models;

public class ProfesorViewModel
{
    public int IdProfesor { get; set; }

    [Required(ErrorMessage = "Ingrese la cédula del profesor.")]
    [StringLength(20, ErrorMessage = "La cédula no puede superar los 20 caracteres.")]
    [Display(Name = "Cédula")]
    public string Cedula { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingrese el nombre del profesor.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingrese los apellidos del profesor.")]
    [StringLength(100, ErrorMessage = "Los apellidos no pueden superar los 100 caracteres.")]
    [Display(Name = "Apellidos")]
    public string Apellido { get; set; } = string.Empty;

    [Range(1, int.MaxValue,
        ErrorMessage = "Seleccione una cuenta de usuario.")]
    [Display(Name = "Cuenta de usuario")]
    public int IdUsuario { get; set; }

    [Range(1, int.MaxValue,
        ErrorMessage = "Seleccione una materia.")]
    [Display(Name = "Materia")]
    public int IdMateria { get; set; }
}