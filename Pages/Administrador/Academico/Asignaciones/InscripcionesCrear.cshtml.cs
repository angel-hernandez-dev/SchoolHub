using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SchoolHub.Models;

namespace SchoolHub.Pages.Administrador.Academico.Inscripciones
{
    public class CrearModel : PageModel
    {
        private readonly SchoolHubContext _context;
        public CrearModel(SchoolHubContext context) => _context = context;

        [BindProperty]
        public Inscripcione Inscripcion { get; set; } = new();

        public SelectList Estudiantes { get; set; } = null!;
        public SelectList Grados { get; set; } = null!;
        public SelectList AniosEscolares { get; set; } = null!;

        public async Task<IActionResult> OnGetAsync()
        {
            await CargarListasAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            ModelState.Clear(); // Limpiamos validaciones de objetos de navegación

            if (Inscripcion.IdEstudiante == 0 || Inscripcion.IdSeccion == 0 || Inscripcion.IdAño == 0)
            {
                ModelState.AddModelError(string.Empty, "⚠️ Debe completar todos los campos de inscripción.");
                await CargarListasAsync();
                return Page();
            }

            // Validar que el estudiante no esté ya inscrito en el MISMO AÑO
            bool yaInscrito = await _context.Inscripciones.AnyAsync(i =>
                i.IdEstudiante == Inscripcion.IdEstudiante && i.IdAño == Inscripcion.IdAño);

            if (yaInscrito)
            {
                ModelState.AddModelError(string.Empty, "⚠️ Este estudiante ya posee una inscripción para el año seleccionado.");
                await CargarListasAsync();
                return Page();
            }

            Inscripcion.FechaInscripcion = DateOnly.FromDateTime(DateTime.Now);
            _context.Inscripciones.Add(Inscripcion);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Administrador/Academico/Asignaciones/Index"); // Regresa al Dashboard
        }

        private async Task CargarListasAsync()
        {
            Estudiantes = new SelectList(await _context.Estudiantes
                .Where(e => e.Estado == 1)
                .Select(e => new { e.IdEstudiante, NombreC = e.Nombre + " " + e.Apellido })
                .ToListAsync(), "IdEstudiante", "NombreC");

            Grados = new SelectList(await _context.Grados.ToListAsync(), "IdGrado", "Nombre");

            AniosEscolares = new SelectList(await _context.AñosEscolares
                .Where(a => a.Activo == 1)
                .ToListAsync(), "IdAño", "Año");
        }

        // Reutilizamos la lógica AJAX para Secciones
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