using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SistemaGestionAcademica.Models;

[Index("IdEstudiante", "IdCurso", Name = "UQ__Matricul__C5858E580380E794", IsUnique = true)]
public partial class Matricula
{
    [Key]
    public int IdMatricula { get; set; }

    public int IdEstudiante { get; set; }

    public int IdCurso { get; set; }

    [InverseProperty("IdMatriculaNavigation")]
    public virtual ICollection<Calificacione> Calificaciones { get; set; } = new List<Calificacione>();

    [ForeignKey("IdCurso")]
    [InverseProperty("Matriculas")]
    public virtual Curso IdCursoNavigation { get; set; } = null!;

    [ForeignKey("IdEstudiante")]
    [InverseProperty("Matriculas")]
    public virtual Estudiante IdEstudianteNavigation { get; set; } = null!;
}
