using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolHub.Models;

namespace SchoolHub.Pages.Administrador.Usuarios
{
    public class IndexModel : PageModel
    {
        private readonly SchoolHub.Models.SchoolHubContext _context;

        public IndexModel(SchoolHub.Models.SchoolHubContext context)
        {
            _context = context;
        }

        public IList<Usuario> Usuario { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Usuario = await _context.Usuarios
                .Include(u => u.IdRolNavigation).ToListAsync();
        }
    }
}
