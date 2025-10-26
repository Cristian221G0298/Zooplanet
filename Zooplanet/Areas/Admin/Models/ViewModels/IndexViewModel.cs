namespace Zooplanet.Areas.Admin.Models.ViewModels
{
    public class IndexViewModel
    {
        public class GestionEspecies
        {
            public int Id { get; set; }
            public string Especie { get; set; } = null!;
            public string Clase { get; set; } = null!;
        }
        public IEnumerable<GestionEspecies> Especies { get; set; } = null!;
    }
}
