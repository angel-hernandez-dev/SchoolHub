using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolHub.Models;

namespace SchoolHub.Pages.Administrador.Profesores
{
    public class DeleteModel : PageModel
    {
        private readonly SchoolHub.Models.SchoolHubContext _context;

        public DeleteModel(SchoolHub.Models.SchoolHubContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Profesore Profesore { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var profesore = await _context.Profesores.FirstOrDefaultAsync(m => m.IdProfesor == id);

            if (profesore is not null)
            {
                Profesore = profesore;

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

            var profesore = await _context.Profesores.FindAsync(id);
            if (profesore != null)
            {
                Profesore = profesore;
                _context.Profesores.Remove(Profesore);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
