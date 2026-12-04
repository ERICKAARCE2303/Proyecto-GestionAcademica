using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SistemaGestionAcademica.Models;

[Index("NombreUsuario", Name = "UQ__Usuarios__6B0F5AE039E52EDE", IsUnique = true)]
public partial class Usuario
{
    [Key]
    public int IdUsuario { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string NombreUsuario { get; set; } = null!;

    [StringLength(500)]
    [Unicode(false)]
    public string ContrasenaHash { get; set; } = null!;

    public int IdRol { get; set; }

    [InverseProperty("IdUsuarioNavigation")]
    public virtual Estudiante? Estudiante { get; set; }

    [ForeignKey("IdRol")]
    [InverseProperty("Usuarios")]
    public virtual Role IdRolNavigation { get; set; } = null!;

    [InverseProperty("IdUsuarioNavigation")]
    public virtual Profesore? Profesore { get; set; }
}
