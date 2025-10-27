namespace Unidad_3___Actividad.Areas.Admin.Models
{
    public class IndexAdminViewModel
    {
        public IEnumerable<EspecieModel> ListaEspecies { get; set; } = null!;
    }
    public class EspecieModel
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string NombreClase { get; set; } = "";

    }

    public class AgregarAdminViewModel
    {
        public string Especie { get; set; } = null!;

        public int? IdClase { get; set; }

        public string? Habitat { get; set; }

        public double? Peso { get; set; }
        public int? Tamaño { get; set; }
        public IFormFile? Imagen { get; set; }
        public string? Observaciones { get; set; }
    }

    public class EditarAdminViewModel:AgregarAdminViewModel
    {
        public int Id { get; set; }
    }

    public class EliminarAdminViewModel:EspecieModel
    {

    }
}
