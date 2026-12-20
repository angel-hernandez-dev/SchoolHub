using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolHub.Models;

namespace SchoolHub.Pages.Perfil
{
    public class ConfiguracionModel : PageModel
    {
        private readonly SchoolHubContext _context;

        public ConfiguracionModel(SchoolHubContext context)
        {
            _context = context;
        }

        [BindProperty]
        public string ContrasenaActual { get; set; } = string.Empty;

        [BindProperty]
        public string NuevaContrasena { get; set; } = string.Empty;

        [BindProperty]
        public string ConfirmarContrasena { get; set; } = string.Empty;

        public string? Mensaje { get; set; }
        public string? Error { get; set; }

        public async Task<IActionResult> OnPostCambiarContrasenaAsync()
        {
            var idUsuarioStr = HttpContext.Session.GetString("IdUsuario");

            if (idUsuarioStr == null)
            {
                return RedirectToPage("/Auth/Login");
            }

            int idUsuario = int.Parse(idUsuarioStr);

            var usuario = await _context.Usuarios.FindAsync(idUsuario);

            if (usuario == null)
            {
                Error = "Usuario no encontrado.";
                return Page();
            }

            // Validar contraseña actual
            if (usuario.Contraseña != ContrasenaActual)
            {
                Error = "La contraseña actual es incorrecta.";
                return Page();
            }

            if (NuevaContrasena != ConfirmarContrasena)
            {
                Error = "Las nuevas contraseñas no coinciden.";
                return Page();
            }

            usuario.Contraseña = NuevaContrasena;

            await _context.SaveChangesAsync();

            Mensaje = "✅ Contraseña actualizada correctamente.";
            return Page();
        }

        // 🔴 CERRAR SESIÓN
        public IActionResult OnPostCerrarSesion()
        {
            HttpContext.Session.Clear();
            return RedirectToPage("/Login/Login");
        }
    }
}
