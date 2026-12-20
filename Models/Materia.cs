using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SchoolHub.Models;

[Table("materias")]
public partial class Materia
{
    [Key]
    [Column("id_materia")]
    public int IdMateria { get; set; }

    [Column("nombre")]
    [StringLength(100)]
    [Unicode(false)]
    public string Nombre { get; set; } = null!;

    [InverseProperty("IdMateriaNavigation")]
    public virtual ICollection<AsignacionesDocente> AsignacionesDocentes { get; set; } = new List<AsignacionesDocente>();

    [InverseProperty("IdMateriaNavigation")]
    public virtual ICollection<Calificacione> Calificaciones { get; set; } = new List<Calificacione>();

    [ForeignKey("IdMateria")]
    [InverseProperty("IdMateria")]
    public virtual ICollection<Profesore> IdProfesors { get; set; } = new List<Profesore>();
}
