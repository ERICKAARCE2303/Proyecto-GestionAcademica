using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SistemaGestionAcademica.Models;

[Index("IdUsuario", Name = "UQ__Profesor__5B65BF96F5132059", IsUnique = true)]
[Index("Cedula", Name = "UQ__Profesor__B4ADFE381284A412", IsUnique = true)]
[Index("IdProfesor", "IdMateria", Name = "UQ__Profesor__DDB6B7C70CCC9346", IsUnique = true)]
public partial class Profesore
{
    [Key]
    public int IdProfesor { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string Cedula { get; set; } = null!;

    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [StringLength(100)]
    public string Apellido { get; set; } = null!;

    public int IdUsuario { get; set; }

    public int IdMateria { get; set; }

    [InverseProperty("Profesore")]
    public virtual ICollection<Curso> Cursos { get; set; } = new List<Curso>();

    [ForeignKey("IdMateria")]
    [InverseProperty("Profesores")]
    public virtual Materia IdMateriaNavigation { get; set; } = null!;

    [ForeignKey("IdUsuario")]
    [InverseProperty("Profesore")]
    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
