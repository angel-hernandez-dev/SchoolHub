using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using SchoolHub.Models;

namespace SchoolHub.Pages.Administrador.Academico.Secciones
{
    public class CreateModel : PageModel
    {
        private readonly SchoolHub.Models.SchoolHubContext _context;

        public CreateModel(SchoolHub.Models.SchoolHubContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
        ViewData["IdGrado"] = new SelectList(_context.Grados, "IdGrado", "IdGrado");
            return Page();
        }

        [BindProperty]
        public Seccione Seccione { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Secciones.Add(Seccione);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
