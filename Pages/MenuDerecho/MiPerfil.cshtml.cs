using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolHub.Models;
using System.Security.Cryptography;
using System.Text;

namespace SchoolHub.Pages.Perfil
{
    public class IndexModel : PageModel
    {
        private readonly SchoolHubContext _context;

        public IndexModel(SchoolHubContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Usuario Usuario { get; set; } = new();


        public async Task<IActionResult> OnGetAsync()
        {
            var idUsuarioStr = HttpContext.Session.GetString("IdUsuario");

            if (string.IsNullOrEmpty(idUsuarioStr))
            {
                return RedirectToPage("/Login/Index");
            }

            int idUsuario = int.Parse(idUsuarioStr);

            Usuario = await _context.Usuarios
                .Include(u => u.IdRolNavigation)
                .FirstAsync(u => u.IdUsuario == idUsuario);

            return Page();
        }

        // 🔹 GUARDAR DATOS DEL PERFIL
        public async Task<IActionResult> OnPostGuardarAsync()
        {
            var usuarioDB = await _context.Usuarios.FindAsync(Usuario.IdUsuario);

            if (usuarioDB == null)
                return RedirectToPage("/Login/Index");

            usuarioDB.Usuario1 = Usuario.Usuario1;

            await _context.SaveChangesAsync();

            TempData["Mensaje"] = "✅ Datos actualizados correctamente";
            return RedirectToPage();
        }
    }
}
