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
    public class IndexModel : PageModel
    {
        private readonly SchoolHubContext _context;

        public IndexModel(SchoolHubContext context)
        {
            _context = context;
        }

        // Cambiamos el nombre a "Materias" (en plural) para mayor claridad
        public IList<Materia> Materias { get; set; } = new List<Materia>();

        public async Task OnGetAsync()
        {
            // .AsNoTracking() mejora el rendimiento en consultas de solo lectura
            // Asegúrate de que la tabla en la DB realmente tenga datos
            Materias = await _context.Materias
                .AsNoTracking()
                .OrderBy(m => m.Nombre) // Opcional: para que salgan ordenadas alfabéticamente
                .ToListAsync();
        }
    }
}