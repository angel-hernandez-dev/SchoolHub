using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SchoolHub.Models;

[Table("profesores")]
public partial class Profesore
{
    [Key]
    [Column("id_profesor")]
    public int IdProfesor { get; set; }

    [Column("nombre")]
    [StringLength(100)]
    [Unicode(false)]
    public string Nombre { get; set; } = null!;

    [Column("apellido")]
    [StringLength(100)]
    [Unicode(false)]
    public string Apellido { get; set; } = null!;

    [Column("especialidad")]
    [StringLength(100)]
    [Unicode(false)]
    public string? Especialidad { get; set; }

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

    [InverseProperty("IdProfesorNavigation")]
    public virtual ICollection<AsignacionesDocente> AsignacionesDocentes { get; set; } = new List<AsignacionesDocente>();

    [ForeignKey("IdProfesor")]
    [InverseProperty("IdProfesors")]
    public virtual ICollection<Materia> IdMateria { get; set; } = new List<Materia>();
}
