using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SistemaGestionAcademica.Models;

[Index("IdUsuario", Name = "UQ__Estudian__5B65BF96DF536711", IsUnique = true)]
[Index("Cedula", Name = "UQ__Estudian__B4ADFE38451619D5", IsUnique = true)]
public partial class Estudiante
{
    [Key]
    public int IdEstudiante { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string Cedula { get; set; } = null!;

    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [StringLength(100)]
    public string Apellido { get; set; } = null!;

    public int IdUsuario { get; set; }
    public int Grado { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string Seccion { get; set; } = null!;

    [ForeignKey("IdUsuario")]
    [InverseProperty("Estudiante")]
    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;

    [InverseProperty("IdEstudianteNavigation")]
    public virtual ICollection<Matricula> Matriculas { get; set; } = new List<Matricula>();
}
