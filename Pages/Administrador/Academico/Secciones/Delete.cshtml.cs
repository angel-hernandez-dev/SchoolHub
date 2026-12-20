using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolHub.Models;

namespace SchoolHub.Pages.Administrador.Academico.Secciones
{
    public class DeleteModel : PageModel
    {
        private readonly SchoolHub.Models.SchoolHubContext _context;

        public DeleteModel(SchoolHub.Models.SchoolHubContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Seccione Seccione { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var seccione = await _context.Secciones.FirstOrDefaultAsync(m => m.IdSeccion == id);

            if (seccione is not null)
            {
                Seccione = seccione;

                return Page();
            }

            return NotFound();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var seccione = await _context.Secciones.FindAsync(id);
            if (seccione != null)
            {
                Seccione = seccione;
                _context.Secciones.Remove(Seccione);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
