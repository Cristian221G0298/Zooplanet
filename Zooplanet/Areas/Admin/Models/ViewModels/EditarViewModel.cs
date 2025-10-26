namespace Zooplanet.Areas.Admin.Models.ViewModels
{
    public class EditarViewModel : AgregarViewModel
    {
        public int Id { get; set; }
        public new IFormFile? Imagen { get; set; }
    }
}
