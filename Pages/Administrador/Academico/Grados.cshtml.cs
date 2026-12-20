using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolHub.Models;

namespace SchoolHub.Pages.Administrador.Grados
{
    public class IndexModel : PageModel
    {
        private readonly SchoolHubContext _context;

        public IndexModel(SchoolHubContext context)
        {
            _context = context;
        }

        public IList<Grado> Grados { get; set; } = default!;

        [BindProperty]
        public Grado NuevoGrado { get; set; } = new Grado();

        [BindProperty]
        public Seccione NuevaSeccion { get; set; } = new Seccione();

        // GET
        public async Task OnGetAsync()
        {
            Grados = await _context.Grados
                .Include(g => g.Secciones)
                .OrderBy(g => g.Nombre)
                .ToListAsync();
        }

        // POST: Agregar nuevo grado
        public async Task<IActionResult> OnPostAgregarGradoAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            _context.Grados.Add(NuevoGrado);
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }

        // POST: Agregar sección a un grado
        public async Task<IActionResult> OnPostAgregarSeccionAsync(int idGrado)
        {
            if (!ModelState.IsValid)
                return Page();

            NuevaSeccion.IdGrado = idGrado;
            _context.Secciones.Add(NuevaSeccion);
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }
    }
}
