using Microsoft.EntityFrameworkCore;
using Unidad_3___Actividad.Areas.Usuario.Models;
using Unidad_3___Actividad.Models.Entities;
using Unidad_3___Actividad.Repositories;

namespace Unidad_3___Actividad.Services
{
    public class ClasesService
    {
        public ClasesService(Repository<Clase> clasesRepository, IWebHostEnvironment hostEnvironment)
        {
            ClasesRepository = clasesRepository;
            HostEnvironment = hostEnvironment;
        }
        public Repository<Clase> ClasesRepository { get; }
        public IWebHostEnvironment HostEnvironment { get; }

        public IndexUsuarioClasesViewModel GetClases()
        {
            IndexUsuarioClasesViewModel vm = new();

            vm.ListaClases = ClasesRepository.GetAll().OrderBy(c => c.Nombre)
                .Select(c => new ClaseModel
                {
                    Id = c.Id,
                    Nombre = c.Nombre ?? "--Sin Nombre--",
                    Descripcion = c.Descripcion ?? "--Sin Descripción--",
                });

            vm.Carrusel = ObtenerImagenesCarrusel();

            return vm;
        }

        public IEnumerable<string> GetNombreClases()
        {
            return ClasesRepository.GetAll().OrderBy(c => c.Nombre)
                .Select(c => c.Nombre ?? "");
        }

        private List<string> ObtenerImagenesCarrusel()
        {
            string carpeta = Path.Combine(HostEnvironment.WebRootPath, "images");
            if (!Directory.Exists(carpeta))
                return new List<string>();

            var archivos = Directory.GetFiles(carpeta)
                                    .Where(f => f.EndsWith(".jpg") || f.EndsWith(".png"))
                                    .Select(f => "/images/" + Path.GetFileName(f))
                                    .ToList();

            return archivos;
        }
    }
}
