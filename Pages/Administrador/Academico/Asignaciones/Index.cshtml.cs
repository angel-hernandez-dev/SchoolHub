using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolHub.Models;

namespace SchoolHub.Pages.Administrador.Academico.Asignaciones
{
    public class IndexModel : PageModel
    {
        private readonly SchoolHubContext _context;
        public IndexModel(SchoolHubContext context) => _context = context;

        public int TotalAsignacionesDocentes { get; set; }
        public int TotalInscripciones { get; set; }
        public int TotalMaterias { get; set; }
        public IList<AsignacionesDocente> AsignacionesRecientes { get; set; } = default!;

        public async Task OnGetAsync()
        {
            // Estadísticas rápidas
            TotalAsignacionesDocentes = await _context.AsignacionesDocentes.CountAsync(a => a.Estado == true);
            TotalInscripciones = await _context.Inscripciones.CountAsync();
            TotalMaterias = await _context.Materias.CountAsync();

            // Lista de las últimas 5 asignaciones para la vista previa
            AsignacionesRecientes = await _context.AsignacionesDocentes
                .Include(a => a.IdProfesorNavigation)
                .Include(a => a.IdMateriaNavigation)
                .Include(a => a.IdSeccionNavigation)
                .OrderByDescending(a => a.IdAsignacion)
                .Take(5)
                .ToListAsync();
        }
    }
}