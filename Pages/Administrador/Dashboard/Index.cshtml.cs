using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SchoolHub.Models; // Asegúrate de usar tu namespace correcto
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SchoolHub.Pages.Administrador
{
    public class IndexModel : PageModel
    {
        private readonly SchoolHubContext _context;

        public IndexModel(SchoolHubContext context)
        {
            _context = context;
        }

        // KPI Cards
        public int TotalEstudiantes { get; set; }
        public int TotalProfesores { get; set; }
        public int TotalUsuarios { get; set; }
        public int TotalGrados { get; set; }

        // Gráfico de Estudiantes por Grado
        public List<string> GradosNombres { get; set; } = new();
        public List<int> EstudiantesPorGrado { get; set; } = new();

        // Gráfico de Género
        public int MasculinoCount { get; set; }
        public int FemeninoCount { get; set; }

        public async Task OnGetAsync()
        {
            // ✅ Totales generales
            TotalEstudiantes = await _context.Estudiantes.CountAsync();
            TotalProfesores = await _context.Profesores.CountAsync();
            TotalUsuarios = await _context.Usuarios.CountAsync();
            TotalGrados = await _context.Grados.CountAsync();

            // ✅ Grados y número de estudiantes por grado
            var grados = await _context.Grados
                .OrderBy(g => g.Nombre)
                .ToListAsync();

            GradosNombres = grados.Select(g => g.Nombre).ToList();

            EstudiantesPorGrado = grados
                .Select(g => _context.Estudiantes.Count(e => e.IdGrado == g.IdGrado))
                .ToList();

            // ✅ Distribución por género
            MasculinoCount = await _context.Estudiantes.CountAsync(e => e.Sexo == "M" || e.Sexo == "m");
            FemeninoCount = await _context.Estudiantes.CountAsync(e => e.Sexo == "F" || e.Sexo == "f");
        }
    }
}
