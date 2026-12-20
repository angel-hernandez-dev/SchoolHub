using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolHub.Models;

namespace SchoolHub.Pages.Administrador.Academico.Secciones
{
    public class EditModel : PageModel
    {
        private readonly SchoolHub.Models.SchoolHubContext _context;

        public EditModel(SchoolHub.Models.SchoolHubContext context)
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

            var seccione =  await _context.Secciones.FirstOrDefaultAsync(m => m.IdSeccion == id);
            if (seccione == null)
            {
                return NotFound();
            }
            Seccione = seccione;
           ViewData["IdGrado"] = new SelectList(_context.Grados, "IdGrado", "IdGrado");
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(Seccione).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SeccioneExists(Seccione.IdSeccion))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool SeccioneExists(int id)
        {
            return _context.Secciones.Any(e => e.IdSeccion == id);
        }
    }
}
