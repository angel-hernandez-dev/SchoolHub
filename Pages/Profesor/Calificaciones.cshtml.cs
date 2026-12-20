using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolHub.Models;

namespace SchoolHub.Pages.Profesor;

// ── ViewModels ──────────────────────────────────────────
public class AsignacionFiltroVM
{
    public int IdMateria { get; set; }
    public string NombreMateria { get; set; } = "";
    public int IdSeccion { get; set; }
    public string NombreSeccion { get; set; } = "";
    public string NombreGrado { get; set; } = "";
}

public class EstudianteCalifVM
{
    public int IdEstudiante { get; set; }
    public string Matricula { get; set; } = "";
    public string NombreCompleto { get; set; } = "";
    public int? IdCalificacion { get; set; }
    public decimal? Nota { get; set; }
    public string? Periodo { get; set; }
}

// ── PageModel ────────────────────────────────────────────
public class CalificacionesModel : PageModel
{
    private readonly SchoolHubContext _context;

    public CalificacionesModel(SchoolHubContext context)
    {
        _context = context;
    }

    // Datos de sesión
    public string NombreProfesor { get; set; } = "";
    public int IdProfesor { get; set; }

    // Filtros seleccionados
    [BindProperty(SupportsGet = true)]
    public int MateriaId { get; set; }

    [BindProperty(SupportsGet = true)]
    public int SeccionId { get; set; }

    [BindProperty(SupportsGet = true)]
    public string Periodo { get; set; } = "";

    // Datos para la vista
    public List<AsignacionFiltroVM> MisAsignaciones { get; set; } = new();
    public List<EstudianteCalifVM> Estudiantes { get; set; } = new();

    public string? Mensaje { get; set; }
    public bool EsError { get; set; }

    // ── GET ──────────────────────────────────────────────
    public async Task<IActionResult> OnGetAsync()
    {
        var redirect = await CargarSesionYProfesor();
        if (redirect != null) return redirect;

        await CargarAsignaciones();
        await CargarEstudiantes();

        return Page();
    }

    // ── POST ─────────────────────────────────────────────
    public async Task<IActionResult> OnPostAsync(
        string accion,
        int idCalificacion,
        int idEstudiante,
        decimal nota,
        int materiaId,
        int seccionId,
        string periodo)
    {
        MateriaId = materiaId;
        SeccionId = seccionId;
        Periodo = periodo;

        var redirect = await CargarSesionYProfesor();
        if (redirect != null) return redirect;

        var año = await _context.AñosEscolares.FirstOrDefaultAsync(a => a.Activo == 1);
        if (año == null)
        {
            Mensaje = "No hay un año escolar activo.";
            EsError = true;
            await CargarAsignaciones();
            await CargarEstudiantes();
            return Page();
        }

        if (accion == "registrar")
        {
            var existe = await _context.Calificaciones.AnyAsync(c =>
                c.IdEstudiante == idEstudiante &&
                c.IdMateria == materiaId &&
                c.IdAño == año.IdAño &&
                c.Periodo == periodo);

            if (existe)
            {
                Mensaje = "Este estudiante ya tiene una nota en este periodo.";
                EsError = true;
            }
            else
            {
                _context.Calificaciones.Add(new Calificacione
                {
                    IdEstudiante = idEstudiante,
                    IdMateria = materiaId,
                    IdAño = año.IdAño,
                    Periodo = periodo,
                    Nota = nota
                });

                await _context.SaveChangesAsync();
                Mensaje = "Nota registrada correctamente.";
            }
        }
        else if (accion == "editar")
        {
            var calif = await _context.Calificaciones.FindAsync(idCalificacion);

            if (calif == null)
            {
                Mensaje = "Calificación no encontrada.";
                EsError = true;
            }
            else
            {
                calif.Nota = nota;
                await _context.SaveChangesAsync();
                Mensaje = "Nota actualizada correctamente.";
            }
        }
        else if (accion == "eliminar")
        {
            var calif = await _context.Calificaciones.FindAsync(idCalificacion);

            if (calif != null)
            {
                _context.Calificaciones.Remove(calif);
                await _context.SaveChangesAsync();
                Mensaje = "Nota eliminada correctamente.";
            }
        }

        await CargarAsignaciones();
        await CargarEstudiantes();

        return Page();
    }

    // ── HELPERS ──────────────────────────────────────────

    private async Task<IActionResult?> CargarSesionYProfesor()
    {
        var usuarioIdStr = HttpContext.Session.GetString("IdUsuario");
        var rol = HttpContext.Session.GetString("Rol");

        if (usuarioIdStr == null || rol != "2") // 2 = profesor
            return RedirectToPage("/Login/Login");

        int usuarioId = int.Parse(usuarioIdStr);

        var usuario = await _context.Usuarios.FindAsync(usuarioId);
        if (usuario == null)
            return RedirectToPage("/Login/Login");

        var profesor = await _context.Profesores
            .FirstOrDefaultAsync(p =>
                (p.Nombre + " " + p.Apellido).ToLower().Contains(usuario.Usuario1.ToLower())
                || usuario.Usuario1.ToLower().Contains(p.Nombre.ToLower()));

        profesor ??= await _context.Profesores.FirstOrDefaultAsync(p => p.Estado == 1);

        if (profesor == null)
            return RedirectToPage("/Login/Login");

        IdProfesor = profesor.IdProfesor;
        NombreProfesor = $"{profesor.Nombre} {profesor.Apellido}";

        return null;
    }

    private async Task CargarAsignaciones()
    {
        MisAsignaciones = await _context.AsignacionesDocentes
            .Include(a => a.IdMateriaNavigation)
            .Include(a => a.IdSeccionNavigation)
                .ThenInclude(s => s.IdGradoNavigation)
            .Where(a => a.IdProfesor == IdProfesor && a.Estado == true)
            .Select(a => new AsignacionFiltroVM
            {
                IdMateria = a.IdMateria,
                NombreMateria = a.IdMateriaNavigation.Nombre,
                IdSeccion = a.IdSeccion,
                NombreSeccion = a.IdSeccionNavigation.Nombre,
                NombreGrado = a.IdSeccionNavigation.IdGradoNavigation.Nombre
            })
            .ToListAsync();
    }

    private async Task CargarEstudiantes()
    {
        if (MateriaId == 0 || SeccionId == 0 || string.IsNullOrEmpty(Periodo))
            return;

        var año = await _context.AñosEscolares.FirstOrDefaultAsync(a => a.Activo == 1);
        if (año == null) return;

        var inscritos = await _context.Inscripciones
            .Include(i => i.IdEstudianteNavigation)
            .Where(i => i.IdSeccion == SeccionId && i.IdAño == año.IdAño)
            .ToListAsync();

        var califs = await _context.Calificaciones
            .Where(c =>
                c.IdMateria == MateriaId &&
                c.IdAño == año.IdAño &&
                c.Periodo == Periodo)
            .ToListAsync();

        Estudiantes = inscritos.Select(i =>
        {
            var calif = califs.FirstOrDefault(c => c.IdEstudiante == i.IdEstudiante);

            return new EstudianteCalifVM
            {
                IdEstudiante = i.IdEstudiante,
                Matricula = i.IdEstudianteNavigation.Matricula,
                NombreCompleto = $"{i.IdEstudianteNavigation.Nombre} {i.IdEstudianteNavigation.Apellido}",
                IdCalificacion = calif?.IdCalificacion,
                Nota = calif?.Nota,
                Periodo = calif?.Periodo
            };
        })
        .OrderBy(e => e.NombreCompleto)
        .ToList();
    }
}