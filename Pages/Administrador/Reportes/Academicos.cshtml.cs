using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolHub.Models;

namespace SchoolHub.Pages.Administrador.Reportes.Academicos
{
    public class IndexModel : PageModel
    {
        private readonly SchoolHubContext _context;

        public IndexModel(SchoolHubContext context)
        {
            _context = context;
        }

        public List<AsignacionesDocente> Resultado { get; set; } = new();

        public async Task OnGetAsync()
        {
            Resultado = await _context.AsignacionesDocentes
                .Include(a => a.IdProfesorNavigation)
                .Include(a => a.IdMateriaNavigation)
                .Include(a => a.IdSeccionNavigation)
                .ThenInclude(s => s.IdGradoNavigation)
                .Where(a => a.Estado == true)
                .ToListAsync();
        }
    }
}
