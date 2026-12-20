using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SchoolHub.Models;

[Table("estudiantes")]
[Index("Matricula", Name = "UQ__estudian__30962D15D71C5CE5", IsUnique = true)]
public partial class Estudiante
{
    [Key]
    [Column("id_estudiante")]
    public int IdEstudiante { get; set; }

    [Column("matricula")]
    [StringLength(20)]
    [Unicode(false)]
    public string Matricula { get; set; } = null!;

    [Column("nombre")]
    [StringLength(100)]
    [Unicode(false)]
    public string Nombre { get; set; } = null!;

    [Column("apellido")]
    [StringLength(100)]
    [Unicode(false)]
    public string Apellido { get; set; } = null!;

    [Column("fecha_nacimiento")]
    public DateOnly? FechaNacimiento { get; set; }

    [Column("sexo")]
    [StringLength(1)]
    [Unicode(false)]
    public string? Sexo { get; set; }

    [Column("direccion")]
    [StringLength(255)]
    [Unicode(false)]
    public string? Direccion { get; set; }

    [Column("telefono")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Telefono { get; set; }

    [Column("correo")]
    [StringLength(100)]
    [Unicode(false)]
    public string? Correo { get; set; }

    [Column("estado")]
    public byte? Estado { get; set; }

    [Column("id_grado")]
    public int? IdGrado { get; set; }

    [InverseProperty("IdEstudianteNavigation")]
    public virtual ICollection<Asistencia> Asistencia { get; set; } = new List<Asistencia>();

    [InverseProperty("IdEstudianteNavigation")]
    public virtual ICollection<Calificacione> Calificaciones { get; set; } = new List<Calificacione>();

    [ForeignKey("IdGrado")]
    [InverseProperty("Estudiantes")]
    public virtual Grado? IdGradoNavigation { get; set; }

    [InverseProperty("IdEstudianteNavigation")]
    public virtual ICollection<Inscripcione> Inscripciones { get; set; } = new List<Inscripcione>();
}
