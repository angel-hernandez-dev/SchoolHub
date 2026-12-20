using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolHub.Models;

namespace SchoolHub.Pages.Auth
{
    public class LoginModel : PageModel
    {
        private readonly SchoolHubContext _context;

        public LoginModel(SchoolHubContext context)
        {
            _context = context;
        } 

        [BindProperty]
        public string Usuario { get; set; } = string.Empty;

        [BindProperty]
        public string Contrasena { get; set; } = string.Empty;

        public string? ErrorMensaje { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(Usuario) || string.IsNullOrWhiteSpace(Contrasena))
            {
                ErrorMensaje = "Debe completar todos los campos.";
                return Page();
            }

            var usuarioDb = await _context.Usuarios
                .Include(u => u.IdRolNavigation)
                .FirstOrDefaultAsync(u =>
                    u.Usuario1 == Usuario &&
                    u.Estado == 1
                );

            if (usuarioDb == null)
            {
                ErrorMensaje = "Usuario o contraseña incorrectos.";
                return Page();
            }

            // 🔥 SIN HASH — comparación directa
            if (usuarioDb.Contraseña != Contrasena)
            {
                ErrorMensaje = "Usuario o contraseña incorrectos.";
                return Page();
            }

            // 🔥 GUARDAR SESIÓN
            HttpContext.Session.SetString("IdUsuario", usuarioDb.IdUsuario.ToString());
            HttpContext.Session.SetString("Usuario", usuarioDb.Usuario1);
            HttpContext.Session.SetString("Rol", usuarioDb.IdRol.ToString());

            // 🔥 REDIRECCIÓN POR ROL
            if (usuarioDb.IdRol == 1)
                return RedirectToPage("/Administrador/Dashboard/Index");

            if (usuarioDb.IdRol == 2)
                return RedirectToPage("/Profesor/Dashboard");

            if (usuarioDb.IdRol == 3)
                return RedirectToPage("/Secretaria/Dashboard");

            ErrorMensaje = "Rol no autorizado.";
            return Page();
        }


    }
}
