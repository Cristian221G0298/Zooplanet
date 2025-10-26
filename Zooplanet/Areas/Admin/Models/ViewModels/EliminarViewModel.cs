using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace Zooplanet.Areas.Admin.Models.ViewModels
{
    public class EliminarViewModel
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string Clase { get; set; } = null!;
    }
}
