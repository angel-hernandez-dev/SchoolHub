using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolHub.Models;

namespace SchoolHub.Pages.Profesor;

public class AsignacionViewModel
{
    public string Materia { get; set; } = "";
    public string Grado { get; set; } = "";
    public string Seccion { get; set; } = "";
    public string Periodo { get; set; } = "";
}

public class AsistenciaViewModel
{
    public string NombreEstudiante { get; set; } = "";
    public DateOnly Fecha { get; set; }
    public string Estado { get; set; } = "";
}

public class DashboardModel : PageModel
{
    private readonly SchoolHubContext _context;

    public DashboardModel(SchoolHubContext context)
    {
        _context = context;
    }

    // ── Datos para la vista ──
    public string NombreProfesor { get; set; } = "";
    public string AñoActivo { get; set; } = "";
    public int TotalMaterias { get; set; }
    public int TotalEstudiantes { get; set; }
    public int CalificacionesRegistradas { get; set; }
    public int AsistenciasHoy { get; set; }

    public List<AsignacionViewModel>
    Asignaciones
    { get; set; } = new();
    public List<AsistenciaViewModel>
        AsistenciasRecientes
    { get; set; } = new();

    public async Task<IActionResult>
        OnGetAsync()
    {
        // ── Verificar sesión ──
        var usuarioIdStr = HttpContext.Session.GetString("IdUsuario");
        var rol = HttpContext.Session.GetString("Rol");

        if (usuarioIdStr == null || rol != "2") // 2 = profesor en tu lógica actual
            return RedirectToPage("/Login/Login");

        int usuarioId = int.Parse(usuarioIdStr);

        // ── Buscar el profesor ligado al usuario ──
        // Se asume que el campo 'usuario' en la tabla usuarios
        // coincide con el nombre del profesor, o puedes ajustar
        // la lógica según cómo hayas vinculado usuario ↔ profesor.
        var usuario = await _context.Usuarios
        .Include(u => u.IdRolNavigation)
        .FirstOrDefaultAsync(u => u.IdUsuario == usuarioId);

        if (usuario == null)
            return RedirectToPage("/Login/Login");

        // Buscar profesor por nombre de usuario (ajusta si tienes FK directa)
        var profesor = await _context.Profesores
        .FirstOrDefaultAsync(p =>
        (p.Nombre + " " + p.Apellido).ToLower().Contains(usuario.Usuario1.ToLower())
        || usuario.Usuario1.ToLower().Contains(p.Nombre.ToLower()));

        if (profesor == null)
        {
            // Fallback: tomar el primer profesor activo (para demo)
            profesor = await _context.Profesores.FirstOrDefaultAsync(p => p.Estado == 1);
        }

        NombreProfesor = profesor != null
        ? $"{profesor.Nombre} {profesor.Apellido}"
        : usuario.Usuario1;

        // ── Año escolar activo ──
        var año = await _context.AñosEscolares.FirstOrDefaultAsync(a => a.Activo == 1);
        AñoActivo = año?.Año ?? "N/A";

        if (profesor == null) return Page();

        // ── Asignaciones del profesor ──
        var asignaciones = await _context.AsignacionesDocentes
        .Include(a => a.IdMateriaNavigation)
        .Include(a => a.IdSeccionNavigation)
        .ThenInclude(s => s.IdGradoNavigation)
        .Where(a => a.IdProfesor == profesor.IdProfesor && a.Estado == true)
        .ToListAsync();

        Asignaciones = asignaciones.Select(a => new AsignacionViewModel
        {
            Materia = a.IdMateriaNavigation.Nombre,
            Grado = a.IdSeccionNavigation.IdGradoNavigation.Nombre,
            Seccion = a.IdSeccionNavigation.Nombre,
            Periodo = a.Periodo
        }).ToList();

        TotalMaterias = Asignaciones.Select(a => a.Materia).Distinct().Count();

        // ── Secciones del profesor ──
        var seccionIds = asignaciones.Select(a => a.IdSeccion).Distinct().ToList();

        // ── Total estudiantes en sus secciones (año activo) ──
        if (año != null)
        {
            TotalEstudiantes = await _context.Inscripciones
            .Where(i => seccionIds.Contains(i.IdSeccion) && i.IdAño == año.IdAño)
            .Select(i => i.IdEstudiante)
            .Distinct()
            .CountAsync();

            // ── Calificaciones registradas por este profesor (año activo) ──
            var materiasIds = asignaciones.Select(a => a.IdMateria).Distinct().ToList();
            CalificacionesRegistradas = await _context.Calificaciones
            .Where(c => materiasIds.Contains(c.IdMateria) && c.IdAño == año.IdAño)
            .CountAsync();
        }

        // ── Asistencias tomadas hoy ──
        var hoy = DateOnly.FromDateTime(DateTime.Today);
        AsistenciasHoy = await _context.Asistencias
        .Where(a => a.Fecha == hoy)
        .CountAsync();

        // ── Asistencias recientes (últimas 8) ──
        var estudiantesIds = await _context.Inscripciones
        .Where(i => seccionIds.Contains(i.IdSeccion))
        .Select(i => i.IdEstudiante)
        .Distinct()
        .ToListAsync();

        AsistenciasRecientes = await _context.Asistencias
        .Include(a => a.IdEstudianteNavigation)
        .Where(a => estudiantesIds.Contains(a.IdEstudiante))
        .OrderByDescending(a => a.Fecha)
        .Take(8)
        .Select(a => new AsistenciaViewModel
        {
            NombreEstudiante = a.IdEstudianteNavigation.Nombre + " " + a.IdEstudianteNavigation.Apellido,
            Fecha = a.Fecha,
            Estado = a.Estado ?? "N/A"
        })
        .ToListAsync();

        return Page();
    }
    public IActionResult OnPostCerrarSesion()
    {
        HttpContext.Session.Clear();
        return RedirectToPage("/Login/Login");
    }
}
