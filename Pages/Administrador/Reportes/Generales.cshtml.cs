using Microsoft.AspNetCore.Mvc.RazorPages;
using SchoolHub.Models;

namespace SchoolHub.Pages.Administrador.Reportes.Generales
{
    public class IndexModel : PageModel
    {
        private readonly SchoolHubContext _context;

        public IndexModel(SchoolHubContext context)
        {
            _context = context;
        }

        public int TotalEstudiantes { get; set; }
        public int TotalDocentes { get; set; }
        public int TotalMaterias { get; set; }
        public int TotalAsignaciones { get; set; }

        public void OnGet()
        {
            TotalEstudiantes = _context.Estudiantes.Count();
            TotalDocentes = _context.Profesores.Count();
            TotalMaterias = _context.Materias.Count();
            TotalAsignaciones = _context.AsignacionesDocentes.Count();
        }
    }
}
