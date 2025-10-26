namespace Zooplanet.Models.ViewModels
{
    public class IndexViewModel
    {
        public class ClasesModel
        {
            public string Nombre { get; set; } = null!;
            public string Descripcion {  get; set; } = null!;
            public int Id { get; set; }
        }
        public IEnumerable<ClasesModel> Clases { get; set; } = null!;
    }
}
