using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolHub.Models;

namespace SchoolHub.Pages.Estudiantes
{
    public class DetailsModel : PageModel
    {
        private readonly SchoolHub.Models.SchoolHubContext _context;

        public DetailsModel(SchoolHub.Models.SchoolHubContext context)
        {
            _context = context;
        }

        public Estudiante Estudiante { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var estudiante = await _context.Estudiantes.FirstOrDefaultAsync(m => m.IdEstudiante == id);

            if (estudiante is not null)
            {
                Estudiante = estudiante;

                return Page();
            }

            return NotFound();
        }
    }
}
