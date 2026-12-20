using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace SchoolHub.Models;

public partial class SchoolHubContext : DbContext
{
    public SchoolHubContext()
    {
    }

    public SchoolHubContext(DbContextOptions<SchoolHubContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AsignacionesDocente> AsignacionesDocentes { get; set; }

    public virtual DbSet<Asistencia> Asistencias { get; set; }

    public virtual DbSet<AñosEscolare> AñosEscolares { get; set; }

    public virtual DbSet<Calificacione> Calificaciones { get; set; }

    public virtual DbSet<Estudiante> Estudiantes { get; set; }

    public virtual DbSet<Grado> Grados { get; set; }

    public virtual DbSet<Inscripcione> Inscripciones { get; set; }

    public virtual DbSet<Materia> Materias { get; set; }

    public virtual DbSet<Permiso> Permisos { get; set; }

    public virtual DbSet<Profesore> Profesores { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Seccione> Secciones { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=SchoolHubConnection");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AsignacionesDocente>(entity =>
        {
            entity.HasKey(e => e.IdAsignacion).HasName("PK__asignaci__C3F7F96601BF8F4B");

            entity.Property(e => e.Estado).HasDefaultValue(true);

            entity.HasOne(d => d.IdGradoNavigation).WithMany(p => p.AsignacionesDocentes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_asignacion_grado");

            entity.HasOne(d => d.IdMateriaNavigation).WithMany(p => p.AsignacionesDocentes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_asig_materia");

            entity.HasOne(d => d.IdProfesorNavigation).WithMany(p => p.AsignacionesDocentes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_asig_porfesor");

            entity.HasOne(d => d.IdSeccionNavigation).WithMany(p => p.AsignacionesDocentes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_asig_seccion");
        });

        modelBuilder.Entity<Asistencia>(entity =>
        {
            entity.HasKey(e => e.IdAsistencia).HasName("PK__asistenc__D0454A9A0F35F6C0");

            entity.HasOne(d => d.IdEstudianteNavigation).WithMany(p => p.Asistencia)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_asis_estudiante");
        });

        modelBuilder.Entity<AñosEscolare>(entity =>
        {
            entity.HasKey(e => e.IdAño).HasName("PK__años_esc__6B8595C777DADA2F");

            entity.Property(e => e.Activo).HasDefaultValue((byte)0);
        });

        modelBuilder.Entity<Calificacione>(entity =>
        {
            entity.HasKey(e => e.IdCalificacion).HasName("PK__califica__38CEF35C11BB58F6");

            entity.HasOne(d => d.IdAñoNavigation).WithMany(p => p.Calificaciones)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_cal_año");

            entity.HasOne(d => d.IdEstudianteNavigation).WithMany(p => p.Calificaciones)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_cal_estudiante");

            entity.HasOne(d => d.IdMateriaNavigation).WithMany(p => p.Calificaciones)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_cal_materia");
        });

        modelBuilder.Entity<Estudiante>(entity =>
        {
            entity.HasKey(e => e.IdEstudiante).HasName("PK__estudian__E0B2763C257A184F");

            entity.Property(e => e.Estado).HasDefaultValue((byte)1);
            entity.Property(e => e.Sexo).IsFixedLength();

            entity.HasOne(d => d.IdGradoNavigation).WithMany(p => p.Estudiantes).HasConstraintName("fk_estudiante_grado");
        });

        modelBuilder.Entity<Grado>(entity =>
        {
            entity.HasKey(e => e.IdGrado).HasName("PK__grados__6DB797EEDF9161DC");
        });

        modelBuilder.Entity<Inscripcione>(entity =>
        {
            entity.HasKey(e => e.IdInscripcion).HasName("PK__inscripc__CB0117BAE21455D4");

            entity.HasOne(d => d.IdAñoNavigation).WithMany(p => p.Inscripciones)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_ins_año");

            entity.HasOne(d => d.IdEstudianteNavigation).WithMany(p => p.Inscripciones)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_ins_estudiante");

            entity.HasOne(d => d.IdSeccionNavigation).WithMany(p => p.Inscripciones)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_ins_seccion");
        });

        modelBuilder.Entity<Materia>(entity =>
        {
            entity.HasKey(e => e.IdMateria).HasName("PK__materias__7E03FD3952ACCC22");
        });

        modelBuilder.Entity<Permiso>(entity =>
        {
            entity.HasKey(e => e.IdPermiso).HasName("PK__permisos__228F224F6A77420D");
        });

        modelBuilder.Entity<Profesore>(entity =>
        {
            entity.HasKey(e => e.IdProfesor).HasName("PK__profesor__159ED6178578171D");

            entity.Property(e => e.Estado).HasDefaultValue((byte)1);

            entity.HasMany(d => d.IdMateria).WithMany(p => p.IdProfesors)
                .UsingEntity<Dictionary<string, object>>(
                    "ProfesorMaterium",
                    r => r.HasOne<Materia>().WithMany()
                        .HasForeignKey("IdMateria")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("fk_pm_materia"),
                    l => l.HasOne<Profesore>().WithMany()
                        .HasForeignKey("IdProfesor")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("fk_pm_profesor"),
                    j =>
                    {
                        j.HasKey("IdProfesor", "IdMateria").HasName("pk_profesor_materia");
                        j.ToTable("profesor_materia");
                        j.IndexerProperty<int>("IdProfesor").HasColumnName("id_profesor");
                        j.IndexerProperty<int>("IdMateria").HasColumnName("id_materia");
                    });
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.IdRol).HasName("PK__roles__6ABCB5E07088D410");

            entity.HasMany(d => d.IdPermisos).WithMany(p => p.IdRols)
                .UsingEntity<Dictionary<string, object>>(
                    "RolesPermiso",
                    r => r.HasOne<Permiso>().WithMany()
                        .HasForeignKey("IdPermiso")
                        .HasConstraintName("FK_roles_permisos_permiso"),
                    l => l.HasOne<Role>().WithMany()
                        .HasForeignKey("IdRol")
                        .HasConstraintName("FK_roles_permisos_rol"),
                    j =>
                    {
                        j.HasKey("IdRol", "IdPermiso");
                        j.ToTable("roles_permisos");
                        j.IndexerProperty<int>("IdRol").HasColumnName("id_rol");
                        j.IndexerProperty<int>("IdPermiso").HasColumnName("id_permiso");
                    });
        });

        modelBuilder.Entity<Seccione>(entity =>
        {
            entity.HasKey(e => e.IdSeccion).HasName("PK__seccione__7C91FD81988C5E7B");

            entity.HasOne(d => d.IdGradoNavigation).WithMany(p => p.Secciones)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_seccion_grado");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK__usuarios__4E3E04AD3BE53504");

            entity.Property(e => e.Estado).HasDefaultValue((byte)1);

            entity.HasOne(d => d.IdRolNavigation).WithMany(p => p.Usuarios)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_usuario_rol");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
