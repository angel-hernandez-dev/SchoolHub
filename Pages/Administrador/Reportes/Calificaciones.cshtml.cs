using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolHub.Models;

namespace SchoolHub.Pages.Administrador.Reportes.Calificaciones
{
    public class IndexModel : PageModel
    {
        private readonly SchoolHubContext _context;

        public IndexModel(SchoolHubContext context)
        {
            _context = context;
        }

        public List<Calificacione> Resultado { get; set; } = new();

        public async Task OnGetAsync()
        {
            Resultado = await _context.Calificaciones
                .Include(c => c.IdEstudianteNavigation)
                .Include(c => c.IdMateriaNavigation)
                .ToListAsync();
        }
    }
}
