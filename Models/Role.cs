using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SistemaGestionAcademica.Models;

[Index("NombreRol", Name = "UQ__Roles__4F0B537F3816833C", IsUnique = true)]
public partial class Role
{
    [Key]
    public int IdRol { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string NombreRol { get; set; } = null!;

    [InverseProperty("IdRolNavigation")]
    public virtual ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}
