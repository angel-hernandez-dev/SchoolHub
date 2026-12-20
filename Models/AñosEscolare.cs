using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SchoolHub.Models;

[Table("años_escolares")]
[Index("Año", Name = "UQ__años_esc__DE2C7146D5A21776", IsUnique = true)]
public partial class AñosEscolare
{
    [Key]
    [Column("id_año")]
    public int IdAño { get; set; }

    [Column("año")]
    [StringLength(9)]
    [Unicode(false)]
    public string Año { get; set; } = null!;

    [Column("activo")]
    public byte? Activo { get; set; }

    [InverseProperty("IdAñoNavigation")]
    public virtual ICollection<Calificacione> Calificaciones { get; set; } = new List<Calificacione>();

    [InverseProperty("IdAñoNavigation")]
    public virtual ICollection<Inscripcione> Inscripciones { get; set; } = new List<Inscripcione>();
}
