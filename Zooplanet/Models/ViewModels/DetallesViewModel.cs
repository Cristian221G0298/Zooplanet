using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace Zooplanet.Models.ViewModels
{
    public class DetallesViewModel
    {
        public int Id { get; set; }
        public int? IdClase { get; set; }
        public string Clase { get; set; } = null!;
        public string Especie { get; set; } = null!;
        public string? Habitat { get; set; }
        public double? Peso { get; set; }
        public int? Tamaño { get; set; }
        public string? Observaciones {  get; set; }
    }
}
