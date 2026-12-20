using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolHub.Models;

namespace SchoolHub.Pages.Administrador.Usuarios
{
    public class RolesModel : PageModel
    {
        private readonly SchoolHubContext _context;

        public RolesModel(SchoolHubContext context)
        {
            _context = context;
        }

        public IList<Usuario> Usuarios { get; set; } = default!;
        public IList<Role> Roles { get; set; } = default!;

        [BindProperty]
        public int SelectedRolId { get; set; }

        // GET
        public async Task OnGetAsync()
        {
            // ✅ Incluir la propiedad de navegación correcta
            Usuarios = await _context.Usuarios
                .Include(u => u.IdRolNavigation)
                .ToListAsync();

            Roles = await _context.Roles.ToListAsync();
        }

        // POST para asignar rol
        public async Task<IActionResult> OnPostAsignarRolAsync(int idUsuario)
        {
            var usuario = await _context.Usuarios.FindAsync(idUsuario);
            if (usuario == null)
                return NotFound();

            usuario.IdRol = SelectedRolId;
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }
    }
}
