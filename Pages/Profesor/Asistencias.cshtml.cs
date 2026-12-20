using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolHub.Models;

namespace SchoolHub.Pages.Profesor;

// ── ViewModels ──────────────────────────────────────────
public class SeccionFiltroVM
{
    public int IdSeccion { get; set; }
    public string NombreSeccion { get; set; } = "";
    public string NombreGrado { get; set; } = "";
}

public class EstudianteAsistenciaVM
{
    public int IdEstudiante { get; set; }
    public string Matricula { get; set; } = "";
    public string NombreCompleto { get; set; } = "";
    public int? IdAsistencia { get; set; }
    public string? Estado { get; set; }
}

public class AsistenciaInputVM
{
    public int IdEstudiante { get; set; }
    public int IdAsistencia { get; set; }
    public string Estado { get; set; } = "Presente";
}

// ── PageModel ────────────────────────────────────────────
public class AsistenciasModel : PageModel
{
    private readonly SchoolHubContext _context;

    public AsistenciasModel(SchoolHubContext context)
    {
        _context = context;
    }

    // Sesión
    public string NombreProfesor { get; set; } = "";
    public int IdProfesor { get; set; }

    // Filtros
    [BindProperty(SupportsGet = true)]
    public int SeccionId { get; set; }

    [BindProperty(SupportsGet = true)]
    public DateOnly Fecha { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    // Datos vista
    public List<SeccionFiltroVM> MisSecciones { get; set; } = new();
    public List<EstudianteAsistenciaVM> Estudiantes { get; set; } = new();

    public string? Mensaje { get; set; }
    public bool EsError { get; set; }

    // ── GET ──────────────────────────────────────────────
    public async Task<IActionResult> OnGetAsync()
    {
        var redirect = await CargarSesionYProfesor();
        if (redirect != null) return redirect;

        await CargarSecciones();
        await CargarEstudiantes();

        return Page();
    }

    // ── POST ─────────────────────────────────────────────
    public async Task<IActionResult> OnPostAsync(
        int seccionId,
        DateOnly fecha,
        List<AsistenciaInputVM> asistencias)
    {
        SeccionId = seccionId;
        Fecha = fecha;

        var redirect = await CargarSesionYProfesor();
        if (redirect != null) return redirect;

        if (asistencias == null || asistencias.Count == 0)
        {
            Mensaje = "No hay datos de asistencia para guardar.";
            EsError = true;
            await CargarSecciones();
            await CargarEstudiantes();
            return Page();
        }

        int guardados = 0;
        int actualizados = 0;

        foreach (var item in asistencias)
        {
            var estadoValido = new[] { "Presente", "Ausente", "Tarde" };
            var estado = estadoValido.Contains(item.Estado) ? item.Estado : "Presente";

            if (item.IdAsistencia > 0)
            {
                var asist = await _context.Asistencias.FindAsync(item.IdAsistencia);
                if (asist != null)
                {
                    asist.Estado = estado;
                    actualizados++;
                }
            }
            else
            {
                var existe = await _context.Asistencias.AnyAsync(a =>
                    a.IdEstudiante == item.IdEstudiante &&
                    a.Fecha == fecha);

                if (!existe)
                {
                    _context.Asistencias.Add(new Asistencia
                    {
                        IdEstudiante = item.IdEstudiante,
                        Fecha = fecha,
                        Estado = estado
                    });
                    guardados++;
                }
                else
                {
                    var asist = await _context.Asistencias.FirstOrDefaultAsync(a =>
                        a.IdEstudiante == item.IdEstudiante &&
                        a.Fecha == fecha);

                    if (asist != null)
                    {
                        asist.Estado = estado;
                        actualizados++;
                    }
                }
            }
        }

        await _context.SaveChangesAsync();

        Mensaje = $"Asistencias guardadas correctamente. ({guardados} nuevas, {actualizados} actualizadas)";

        await CargarSecciones();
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

    private async Task CargarSecciones()
    {
        MisSecciones = await _context.AsignacionesDocentes
            .Include(a => a.IdSeccionNavigation)
                .ThenInclude(s => s.IdGradoNavigation)
            .Where(a => a.IdProfesor == IdProfesor && a.Estado == true)
            .Select(a => new SeccionFiltroVM
            {
                IdSeccion = a.IdSeccion,
                NombreSeccion = a.IdSeccionNavigation.Nombre,
                NombreGrado = a.IdSeccionNavigation.IdGradoNavigation.Nombre
            })
            .ToListAsync();

        MisSecciones = MisSecciones
            .GroupBy(s => s.IdSeccion)
            .Select(g => g.First())
            .ToList();
    }

    private async Task CargarEstudiantes()
    {
        if (SeccionId == 0) return;

        var año = await _context.AñosEscolares.FirstOrDefaultAsync(a => a.Activo == 1);
        if (año == null) return;

        var inscritos = await _context.Inscripciones
            .Include(i => i.IdEstudianteNavigation)
            .Where(i => i.IdSeccion == SeccionId && i.IdAño == año.IdAño)
            .ToListAsync();

        var estudiantesIds = inscritos.Select(i => i.IdEstudiante).ToList();

        var asistenciasHoy = await _context.Asistencias
            .Where(a => estudiantesIds.Contains(a.IdEstudiante) && a.Fecha == Fecha)
            .ToListAsync();

        Estudiantes = inscritos.Select(i =>
        {
            var asist = asistenciasHoy.FirstOrDefault(a => a.IdEstudiante == i.IdEstudiante);

            return new EstudianteAsistenciaVM
            {
                IdEstudiante = i.IdEstudiante,
                Matricula = i.IdEstudianteNavigation.Matricula,
                NombreCompleto = $"{i.IdEstudianteNavigation.Nombre} {i.IdEstudianteNavigation.Apellido}",
                IdAsistencia = asist?.IdAsistencia,
                Estado = asist?.Estado
            };
        })
        .OrderBy(e => e.NombreCompleto)
        .ToList();
    }
}