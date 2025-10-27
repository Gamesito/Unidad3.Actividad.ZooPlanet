using Unidad_3___Actividad.Areas.Admin.Models;

namespace Unidad_3___Actividad.Areas.Usuario.Models
{
    public class IndexUsuarioClasesViewModel
    {
        public IEnumerable<ClaseModel> ListaClases { get; set; } = null!;
        public List<string> Carrusel { get; set; } = null!;
    }
    public class ClaseModel
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public string Descripcion { get; set; } = "";
    }

    public class EspeciesUsuarioViewModel
    {
        public string NombreClase { get; set; } = "";
        public IEnumerable<EspecieModel> ListaEspecies { get; set; } = null!;
    }

    public class DetallesUsuarioViewModel
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public string NombreClase { get; set; } = "";
        public string Habitat { get; set; } = "";
        public double? Peso { get; set; }
        public double? Tamaño { get; set; }
        public string Observaciones { get; set; } = "";  
    }
}
