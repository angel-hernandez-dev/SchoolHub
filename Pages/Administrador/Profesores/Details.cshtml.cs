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
    public class DetailsModel : PageModel
    {
        private readonly SchoolHub.Models.SchoolHubContext _context;

        public DetailsModel(SchoolHub.Models.SchoolHubContext context)
        {
            _context = context;
        }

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
    }
}
