using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using SchoolHub.Models;

namespace SchoolHub.Pages.Administrador.Usuarios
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
        ViewData["IdRol"] = new SelectList(_context.Roles, "IdRol", "IdRol");
            return Page();
        }

        [BindProperty]
        public Usuario Usuario { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Usuarios.Add(Usuario);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
