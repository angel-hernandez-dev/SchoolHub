using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolHub.Models;

namespace SchoolHub.Pages.Administrador.Reportes.Estudiantes
{
    public class IndexModel : PageModel
    {
        private readonly SchoolHubContext _context;

        public IndexModel(SchoolHubContext context)
        {
            _context = context;
        }

        public SelectList Grados { get; set; }

        public List<Estudiante> Resultado { get; set; } = new();

        [BindProperty]
        public int? IdGrado { get; set; }

        public void OnGet()
        {
            CargarGrados();
        }

        public async Task OnPostAsync()
        {
            CargarGrados();

            var query = _context.Estudiantes
                .Include(e => e.IdGradoNavigation)
                .AsQueryable();

            if (IdGrado.HasValue)
            {
                query = query.Where(e => e.IdGrado == IdGrado);
            }

            Resultado = await query.ToListAsync();
        }

        private void CargarGrados()
        {
            Grados = new SelectList(_context.Grados, "IdGrado", "Nombre");
        }
    }
}
