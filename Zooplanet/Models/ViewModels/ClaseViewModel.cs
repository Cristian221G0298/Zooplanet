namespace Zooplanet.Models.ViewModels
{
    public class ClaseViewModel
    {
        public class EspeciesModel
        {
            public int Id { get; set; }
            public string Especie { get; set; } = null!;
        }
        public string Clase { get; set; } = null!;
        public IEnumerable<EspeciesModel> Especies { get; set; } = null!;
    }
}
