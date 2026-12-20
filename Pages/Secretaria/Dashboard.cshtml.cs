using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolHub.Models;

namespace SchoolHub.Pages.Secretaria;

public class ProfesorViewModel
{
    public string NombreCompleto { get; set; } = "";
    public string Especialidad { get; set; } = "";
}

public class AsignacionRecienteViewModel
{
    public string NombreProfesor { get; set; } = "";
    public string NombreMateria { get; set; } = "";
    public string NombreSeccion { get; set; } = "";
}

public class DashboardModel : PageModel
{
    private readonly SchoolHubContext _context;

    public DashboardModel(SchoolHubContext context)
    {
        _context = context;
    }

    // ===============================
    // DATOS USUARIO
    // ===============================

    public string NombreUsuario { get; set; } = "";

    // ===============================
    // ESTADÍSTICAS
    // ===============================

    public int TotalProfesores { get; set; }

    public int TotalMaterias { get; set; }

    public int TotalSecciones { get; set; }

    public int TotalAsignaciones { get; set; }

    // ===============================
    // LISTAS
    // ===============================

    public List<ProfesorViewModel> UltimosProfesores { get; set; } = new();

    public List<AsignacionRecienteViewModel> UltimasAsignaciones { get; set; } = new();

    // ===============================
    // GET
    // ===============================

    public async Task<IActionResult> OnGetAsync()
    {
        // ===============================
        // VALIDAR SESIÓN
        // ===============================

        var usuarioIdStr = HttpContext.Session.GetString("IdUsuario");
        var rol = HttpContext.Session.GetString("Rol");

        // SECRETARIA = ROL 3
        if (usuarioIdStr == null || rol != "3")
        {
            return RedirectToPage("/Auth/Login");
        }

        int usuarioId = int.Parse(usuarioIdStr);

        // ===============================
        // OBTENER USUARIO
        // ===============================

        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.IdUsuario == usuarioId);

        if (usuario == null)
        {
            HttpContext.Session.Clear();
            return RedirectToPage("/Auth/Login");
        }

        NombreUsuario = usuario.Usuario1;

        // ===============================
        // ESTADÍSTICAS
        // ===============================

        TotalProfesores = await _context.Profesores.CountAsync();

        TotalMaterias = await _context.Materias.CountAsync();

        TotalSecciones = await _context.Secciones.CountAsync();

        TotalAsignaciones = await _context.AsignacionesDocentes.CountAsync();

        // ===============================
        // ÚLTIMOS PROFESORES
        // ===============================

        UltimosProfesores = await _context.Profesores
    .OrderByDescending(p => p.IdProfesor)
    .Take(5)
    .Select(p => new ProfesorViewModel
    {
        NombreCompleto = p.Nombre + " " + p.Apellido,
        Especialidad = "Profesor"
    })
    .ToListAsync();

        // ===============================
        // ÚLTIMAS ASIGNACIONES
        // ===============================

        UltimasAsignaciones = await _context.AsignacionesDocentes
            .Include(a => a.IdProfesorNavigation)
            .Include(a => a.IdMateriaNavigation)
            .Include(a => a.IdSeccionNavigation)
            .OrderByDescending(a => a.IdAsignacion)
            .Take(5)
            .Select(a => new AsignacionRecienteViewModel
            {
                NombreProfesor =
                    a.IdProfesorNavigation.Nombre + " " +
                    a.IdProfesorNavigation.Apellido,

                NombreMateria =
                    a.IdMateriaNavigation.Nombre,

                NombreSeccion =
                    a.IdSeccionNavigation.Nombre
            })
            .ToListAsync();

        return Page();
    }

    // ===============================
    // CERRAR SESIÓN
    // ===============================

    public IActionResult OnPostCerrarSesion()
    {
        HttpContext.Session.Clear();

        return RedirectToPage("/Auth/Login");
    }
}