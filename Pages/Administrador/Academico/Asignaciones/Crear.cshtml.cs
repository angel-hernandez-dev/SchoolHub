using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolHub.Models;

namespace SchoolHub.Pages.Administrador.Academico.Asignaciones
{
    public class CrearModel : PageModel
    {
        private readonly SchoolHubContext _context;

        public CrearModel(SchoolHubContext context) => _context = context;

        [BindProperty]
        public AsignacionesDocente Asignacion { get; set; } = new();

        public SelectList Docentes { get; set; } = null!;
        public SelectList Materias { get; set; } = null!;
        public SelectList Grados { get; set; } = null!;

        public async Task<IActionResult> OnGetAsync()
        {
            await CargarListasAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Limpiar validaciones de objetos de navegación (evita error 500)
            ModelState.Clear();

            // Validar campos requeridos según tu DB
            if (Asignacion.IdProfesor == 0 || Asignacion.IdMateria == 0 ||
                Asignacion.IdSeccion == 0 || Asignacion.IdGrado == 0 || string.IsNullOrEmpty(Asignacion.Periodo))
            {
                ModelState.AddModelError(string.Empty, "⚠️ Todos los campos son obligatorios.");
                await CargarListasAsync();
                return Page();
            }

            try
            {
                // Verificar si ya existe (Evita violar el CONSTRAINT UNIQUE uq_asignacion)
                bool existe = await _context.AsignacionesDocentes.AnyAsync(a =>
                    a.IdProfesor == Asignacion.IdProfesor &&
                    a.IdMateria == Asignacion.IdMateria &&
                    a.IdSeccion == Asignacion.IdSeccion &&
                    a.Periodo == Asignacion.Periodo);

                if (existe)
                {
                    ModelState.AddModelError(string.Empty, "⚠️ Este profesor ya tiene esta materia asignada en este periodo.");
                    await CargarListasAsync();
                    return Page();
                }

                Asignacion.Estado = true; // El campo BIT en SQL
                _context.AsignacionesDocentes.Add(Asignacion);
                await _context.SaveChangesAsync();

                return RedirectToPage("./Index");
            }
            catch (Exception ex)
            {
                var errorReal = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                ModelState.AddModelError(string.Empty, "Error de DB: " + errorReal);
                await CargarListasAsync();
                return Page();
            }
        }

        private async Task CargarListasAsync()
        {
            Docentes = new SelectList(await _context.Profesores.Where(p => p.Estado == 1)
                .Select(p => new { p.IdProfesor, NombreC = p.Nombre + " " + p.Apellido }).ToListAsync(), "IdProfesor", "NombreC");

            Materias = new SelectList(await _context.Materias.ToListAsync(), "IdMateria", "Nombre");
            Grados = new SelectList(await _context.Grados.ToListAsync(), "IdGrado", "Nombre");
        }

        public async Task<JsonResult> OnGetSeccionesPorGrado(int idGrado)
        {
            var secciones = await _context.Secciones
                .Where(s => s.IdGrado == idGrado)
                .Select(s => new { idSeccion = s.IdSeccion, nombre = s.Nombre })
                .ToListAsync();
            return new JsonResult(secciones);
        }
    }
}