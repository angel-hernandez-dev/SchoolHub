using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SchoolHub.Models;

[Table("usuarios")]
[Index("Usuario1", Name = "UQ__usuarios__9AFF8FC615C8D34B", IsUnique = true)]
public partial class Usuario
{
    [Key]
    [Column("id_usuario")]
    public int IdUsuario { get; set; }

    [Column("usuario")]
    [StringLength(50)]
    [Unicode(false)]
    public string Usuario1 { get; set; } = null!;

    [Column("contraseña")]
    [StringLength(255)]
    [Unicode(false)]
    public string Contraseña { get; set; } = null!;

    [Column("id_rol")]
    public int IdRol { get; set; }

    [Column("estado")]
    public byte? Estado { get; set; }

    [ForeignKey("IdRol")]
    [InverseProperty("Usuarios")]
    public virtual Role IdRolNavigation { get; set; } = null!;
}
