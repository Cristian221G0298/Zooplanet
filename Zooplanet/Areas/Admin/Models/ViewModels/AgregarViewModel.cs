namespace Zooplanet.Areas.Admin.Models.ViewModels
{
    public class AgregarViewModel
    {
        public IEnumerable<string>? Clases { get; set; }
        public string Nombre { get; set; } = null!;
        public string Clase { get; set; } = null!;
        public string Habitat { get; set; } = null!;
        public double Peso { get; set; }
        public int Tamaño { get; set; }
        public IFormFile Imagen { get; set; } = null!;
        public string Observaciones { get; set; } = null!;
    }
}
