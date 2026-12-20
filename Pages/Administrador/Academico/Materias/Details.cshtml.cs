using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolHub.Models;

namespace SchoolHub.Pages.Administrador.Academico.Materias
{
    public class DetailsModel : PageModel
    {
        private readonly SchoolHub.Models.SchoolHubContext _context;

        public DetailsModel(SchoolHub.Models.SchoolHubContext context)
        {
            _context = context;
        }

        public Materia Materia { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var materia = await _context.Materias.FirstOrDefaultAsync(m => m.IdMateria == id);

            if (materia is not null)
            {
                Materia = materia;

                return Page();
            }

            return NotFound();
        }
    }
}
