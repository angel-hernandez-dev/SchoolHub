using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolHub.Models;

namespace SchoolHub.Pages.Profesor;

// ── ViewModel ───────────────────────────────────────────
public class AsignacionDetalleVM
{
    public int IdMateria { get; set; }
    public string NombreMateria { get; set; } = "";
    public int IdSeccion { get; set; }
    public string NombreSeccion { get; set; } = "";
    public string NombreGrado { get; set; } = "";
    public string Periodo { get; set; } = "";
    public bool Activo { get; set; }
    public int TotalEstudiantes { get; set; }
    public int TotalCalificaciones { get; set; }
}

// ── PageModel ────────────────────────────────────────────
public class MisAsignacionesModel : PageModel
{
    private readonly SchoolHubContext _context;

    public MisAsignacionesModel(SchoolHubContext context)
    {
        _context = context;
    }

    public string NombreProfesor { get; set; } = "";
    public int IdProfesor { get; set; }
    public string AñoActivo { get; set; } = "";
    public List<AsignacionDetalleVM> Asignaciones { get; set; } = new();

    public async Task<IActionResult> OnGetAsync()
    {
        // ── SESIÓN CORREGIDA ──
        var usuarioIdStr = HttpContext.Session.GetString("IdUsuario");
        var rol = HttpContext.Session.GetString("Rol");

        if (usuarioIdStr == null || rol != "2") // 2 = profesor
            return RedirectToPage("/Login/Login");

        int usuarioId = int.Parse(usuarioIdStr);

        var usuario = await _context.Usuarios.FindAsync(usuarioId);
        if (usuario == null)
            return RedirectToPage("/Login/Login");

        // ── PROFESOR ──
        var profesor = await _context.Profesores
            .FirstOrDefaultAsync(p =>
                (p.Nombre + " " + p.Apellido).ToLower().Contains(usuario.Usuario1.ToLower())
                || usuario.Usuario1.ToLower().Contains(p.Nombre.ToLower()));

        profesor ??= await _context.Profesores.FirstOrDefaultAsync(p => p.Estado == 1);

        if (profesor == null)
            return RedirectToPage("/Login/Login");

        IdProfesor = profesor.IdProfesor;
        NombreProfesor = $"{profesor.Nombre} {profesor.Apellido}";

        // ── AÑO ACTIVO ──
        var año = await _context.AñosEscolares.FirstOrDefaultAsync(a => a.Activo == 1);
        AñoActivo = año?.Año ?? "N/A";

        // ── ASIGNACIONES ──
        var asignaciones = await _context.AsignacionesDocentes
            .Include(a => a.IdMateriaNavigation)
            .Include(a => a.IdSeccionNavigation)
                .ThenInclude(s => s.IdGradoNavigation)
            .Where(a => a.IdProfesor == IdProfesor)
            .OrderBy(a => a.IdMateriaNavigation.Nombre)
            .ToListAsync();

        foreach (var asig in asignaciones)
        {
            int totalEst = 0;
            int totalCal = 0;

            if (año != null)
            {
                totalEst = await _context.Inscripciones
                    .Where(i => i.IdSeccion == asig.IdSeccion && i.IdAño == año.IdAño)
                    .CountAsync();

                totalCal = await _context.Calificaciones
                    .Where(c =>
                        c.IdMateria == asig.IdMateria &&
                        c.IdAño == año.IdAño &&
                        c.Periodo == asig.Periodo)
                    .CountAsync();
            }

            Asignaciones.Add(new AsignacionDetalleVM
            {
                IdMateria = asig.IdMateria,
                NombreMateria = asig.IdMateriaNavigation.Nombre,
                IdSeccion = asig.IdSeccion,
                NombreSeccion = asig.IdSeccionNavigation.Nombre,
                NombreGrado = asig.IdSeccionNavigation.IdGradoNavigation.Nombre,
                Periodo = asig.Periodo,
                Activo = asig.Estado ?? false,
                TotalEstudiantes = totalEst,
                TotalCalificaciones = totalCal
            });
        }

        return Page();
    }
}