using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolHub.Models;


namespace SchoolHub.Pages.Administrador.Usuarios
{
    public class ListaModel : PageModel
    {
        private readonly SchoolHubContext _context;

        public ListaModel(SchoolHubContext context)
        {
            _context = context;
        }

        public IList<Usuario> Usuarios { get; set; } = new List<Usuario>();

        public async Task OnGetAsync()
        {
            Usuarios = await _context.Usuarios
                .Include(u => u.IdRolNavigation)
                .OrderBy(u => u.Usuario1)
                .ToListAsync();
        }
    }
}
