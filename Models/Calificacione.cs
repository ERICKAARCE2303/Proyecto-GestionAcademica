using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SistemaGestionAcademica.Models;

[Index("IdMatricula", "Actividad", Name = "UQ__Califica__B639776D521330E9", IsUnique = true)]
public partial class Calificacione
{
    [Key]
    public int IdCalificacion { get; set; }

    public int IdMatricula { get; set; }

    [StringLength(50)]
    public string Actividad { get; set; } = null!;

    [Column(TypeName = "decimal(5, 2)")]
    public decimal? Nota { get; set; }

    [StringLength(500)]
    public string? Anotacion { get; set; }

    [ForeignKey("IdMatricula")]
    [InverseProperty("Calificaciones")]
    public virtual Matricula IdMatriculaNavigation { get; set; } = null!;
}
