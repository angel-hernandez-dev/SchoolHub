using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SchoolHub.Models;

[Table("asignaciones_docentes")]
[Index("IdProfesor", "IdMateria", "IdSeccion", "Periodo", Name = "uq_asignacion", IsUnique = true)]
public partial class AsignacionesDocente
{
    [Key]
    [Column("id_asignacion")]
    public int IdAsignacion { get; set; }

    [Column("id_profesor")]
    public int IdProfesor { get; set; }

    [Column("id_materia")]
    public int IdMateria { get; set; }

    [Column("id_seccion")]
    public int IdSeccion { get; set; }

    [Column("periodo")]
    [StringLength(20)]
    [Unicode(false)]
    public string Periodo { get; set; } = null!;

    [Column("estado")]
    public bool? Estado { get; set; }

    [Column("id_grado")]
    public int IdGrado { get; set; }

    [ForeignKey("IdGrado")]
    [InverseProperty("AsignacionesDocentes")]
    public virtual Grado IdGradoNavigation { get; set; } = null!;

    [ForeignKey("IdMateria")]
    [InverseProperty("AsignacionesDocentes")]
    public virtual Materia IdMateriaNavigation { get; set; } = null!;

    [ForeignKey("IdProfesor")]
    [InverseProperty("AsignacionesDocentes")]
    public virtual Profesore IdProfesorNavigation { get; set; } = null!;

    [ForeignKey("IdSeccion")]
    [InverseProperty("AsignacionesDocentes")]
    public virtual Seccione IdSeccionNavigation { get; set; } = null!;
}
