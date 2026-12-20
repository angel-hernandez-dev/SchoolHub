using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SchoolHub.Models;

[Table("calificaciones")]
public partial class Calificacione
{
    [Key]
    [Column("id_calificacion")]
    public int IdCalificacion { get; set; }

    [Column("id_estudiante")]
    public int IdEstudiante { get; set; }

    [Column("id_materia")]
    public int IdMateria { get; set; }

    [Column("id_año")]
    public int IdAño { get; set; }

    [Column("periodo")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Periodo { get; set; }

    [Column("nota", TypeName = "decimal(5, 2)")]
    public decimal? Nota { get; set; }

    [ForeignKey("IdAño")]
    [InverseProperty("Calificaciones")]
    public virtual AñosEscolare IdAñoNavigation { get; set; } = null!;

    [ForeignKey("IdEstudiante")]
    [InverseProperty("Calificaciones")]
    public virtual Estudiante IdEstudianteNavigation { get; set; } = null!;

    [ForeignKey("IdMateria")]
    [InverseProperty("Calificaciones")]
    public virtual Materia IdMateriaNavigation { get; set; } = null!;
}
