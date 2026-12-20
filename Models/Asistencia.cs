using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SchoolHub.Models;

[Table("asistencias")]
public partial class Asistencia
{
    [Key]
    [Column("id_asistencia")]
    public int IdAsistencia { get; set; }

    [Column("id_estudiante")]
    public int IdEstudiante { get; set; }

    [Column("fecha")]
    public DateOnly Fecha { get; set; }

    [Column("estado")]
    [StringLength(10)]
    [Unicode(false)]
    public string? Estado { get; set; }

    [ForeignKey("IdEstudiante")]
    [InverseProperty("Asistencia")]
    public virtual Estudiante IdEstudianteNavigation { get; set; } = null!;
}
