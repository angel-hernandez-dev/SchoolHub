using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolHub.Models;

namespace SchoolHub.Pages.Administrador.Reportes.Asistencia
{
    public class IndexModel : PageModel
    {
        private readonly SchoolHubContext _context;

        public IndexModel(SchoolHubContext context)
        {
            _context = context;
        }

        public List<Models.Asistencia> Resultado { get; set; } = new();

        public async Task OnGetAsync()
        {
            Resultado = await _context.Asistencias
                .Include(a => a.IdEstudianteNavigation)
                .ToListAsync();
        }
    }
}
