using System.ComponentModel.DataAnnotations;

namespace SistemaGestionAcademica.Models;

public class UsuarioViewModel
{
    public int IdUsuario { get; set; }

    [Required(ErrorMessage = "Ingrese el nombre de usuario.")]
    [StringLength(100)]
    [Display(Name = "Nombre de usuario")]
    public string NombreUsuario { get; set; } = string.Empty;

    [StringLength(100, MinimumLength = 8,
        ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
    [DataType(DataType.Password)]
    [Display(Name = "Contraseña")]
    public string? Contrasena { get; set; }

    [DataType(DataType.Password)]
    [Compare("Contrasena",
        ErrorMessage = "Las contraseñas no coinciden.")]
    [Display(Name = "Confirmar contraseña")]
    public string? ConfirmarContrasena { get; set; }

    [Range(1, int.MaxValue,
        ErrorMessage = "Seleccione un rol.")]
    [Display(Name = "Rol")]
    public int IdRol { get; set; }
}