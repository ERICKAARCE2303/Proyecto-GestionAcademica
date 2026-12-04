using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SistemaGestionAcademica.Models;

[Index("NombreMateria", Name = "UQ__Materias__5A6D7C032761CE6D", IsUnique = true)]
public partial class Materia
{
    [Key]
    public int IdMateria { get; set; }

    [Required(ErrorMessage = "Ingrese el nombre de la materia.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    [Display(Name = "Nombre de la materia")]
    public string NombreMateria { get; set; } = null!;

    [InverseProperty("IdMateriaNavigation")]
    public virtual ICollection<Curso> Cursos { get; set; } = new List<Curso>();

    [InverseProperty("IdMateriaNavigation")]
    public virtual ICollection<Profesore> Profesores { get; set; } = new List<Profesore>();
}
