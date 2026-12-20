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
    public class IndexModel : PageModel
    {
        private readonly SchoolHub.Models.SchoolHubContext _context;

        public IndexModel(SchoolHub.Models.SchoolHubContext context)
        {
            _context = context;
        }

        public IList<Profesore> Profesore { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Profesore = await _context.Profesores.ToListAsync();
        }
    }
}
