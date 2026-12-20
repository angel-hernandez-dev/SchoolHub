using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SchoolHub.Models;

[Table("inscripciones")]
[Index("IdEstudiante", "IdAño", Name = "uq_estudiante_año", IsUnique = true)]
public partial class Inscripcione
{
    [Key]
    [Column("id_inscripcion")]
    public int IdInscripcion { get; set; }

    [Column("id_estudiante")]
    public int IdEstudiante { get; set; }

    [Column("id_seccion")]
    public int IdSeccion { get; set; }

    [Column("id_año")]
    public int IdAño { get; set; }

    [Column("fecha_inscripcion")]
    public DateOnly? FechaInscripcion { get; set; }

    [ForeignKey("IdAño")]
    [InverseProperty("Inscripciones")]
    public virtual AñosEscolare IdAñoNavigation { get; set; } = null!;

    [ForeignKey("IdEstudiante")]
    [InverseProperty("Inscripciones")]
    public virtual Estudiante IdEstudianteNavigation { get; set; } = null!;

    [ForeignKey("IdSeccion")]
    [InverseProperty("Inscripciones")]
    public virtual Seccione IdSeccionNavigation { get; set; } = null!;
}
