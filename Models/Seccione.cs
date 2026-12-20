using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SchoolHub.Models;

[Table("secciones")]
public partial class Seccione
{
    [Key]
    [Column("id_seccion")]
    public int IdSeccion { get; set; }

    [Column("id_grado")]
    public int IdGrado { get; set; }

    [Column("nombre")]
    [StringLength(10)]
    [Unicode(false)]
    public string Nombre { get; set; } = null!;

    [InverseProperty("IdSeccionNavigation")]
    public virtual ICollection<AsignacionesDocente> AsignacionesDocentes { get; set; } = new List<AsignacionesDocente>();

    [ForeignKey("IdGrado")]
    [InverseProperty("Secciones")]
    public virtual Grado IdGradoNavigation { get; set; } = null!;

    [InverseProperty("IdSeccionNavigation")]
    public virtual ICollection<Inscripcione> Inscripciones { get; set; } = new List<Inscripcione>();
}
