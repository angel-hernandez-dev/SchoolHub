using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolHub.Models;

namespace SchoolHub.Pages.Administrador.AnosEscolares
{
    public class IndexModel : PageModel
    {
        private readonly SchoolHubContext _context;

        public IndexModel(SchoolHubContext context)
        {
            _context = context;
        }

        public IList<AñosEscolare> AnosEscolares { get; set; } = default!;

        [BindProperty]
        public AñosEscolare NuevoAno { get; set; } = new AñosEscolare();

        [BindProperty]
        public bool ActivoCheck { get; set; }


        public async Task OnGetAsync()
        {
            AnosEscolares = await _context.AñosEscolares
                .OrderByDescending(a => a.Año)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostAgregarAnoAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            if (NuevoAno.Activo == 1)
            {
                var añosActivos = _context.AñosEscolares.Where(a => a.Activo == 1);
                foreach (var a in añosActivos)
                    a.Activo = 0;
            }

            NuevoAno.Activo = ActivoCheck ? (byte)1 : (byte)0;
            _context.AñosEscolares.Add(NuevoAno);
            await _context.SaveChangesAsync();


            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostActivarAnoAsync(int id)
        {
            var año = await _context.AñosEscolares.FindAsync(id);
            if (año == null)
                return NotFound();

            var añosActivos = _context.AñosEscolares.Where(a => a.Activo == 1);
            foreach (var a in añosActivos)
                a.Activo = 0;

            año.Activo = 1;
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }
    }
}
