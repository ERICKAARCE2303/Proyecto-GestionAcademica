using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SistemaGestionAcademica.Models;

[Index("IdMateria", "Grado", "Seccion", Name = "UQ__Cursos__06E4D1FD28F0B5F0", IsUnique = true)]
public partial class Curso
{
    [Key]
    public int IdCurso { get; set; }

    public int IdMateria { get; set; }

    public int Grado { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string Seccion { get; set; } = null!;

    public int IdProfesor { get; set; }

    [Column(TypeName = "decimal(5, 2)")]
    public decimal PorcentajeTareas { get; set; } = 20m;

    [Column(TypeName = "decimal(5, 2)")]
    public decimal PorcentajeExamenes { get; set; } = 20m;

    [Column(TypeName = "decimal(5, 2)")]
    public decimal PorcentajeExposiciones { get; set; } = 20m;

    [Column(TypeName = "decimal(5, 2)")]
    public decimal PorcentajeProyecto { get; set; } = 40m;

    [ForeignKey("IdMateria")]
    [InverseProperty("Cursos")]
    public virtual Materia IdMateriaNavigation { get; set; } = null!;

    [InverseProperty("IdCursoNavigation")]
    public virtual ICollection<Matricula> Matriculas { get; set; } = new List<Matricula>();

    [ForeignKey("IdProfesor, IdMateria")]
    [InverseProperty("Cursos")]
    public virtual Profesore Profesore { get; set; } = null!;
}