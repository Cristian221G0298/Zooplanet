using Zooplanet.Models.Entities;
using Zooplanet.Repositories;
using static Zooplanet.Models.ViewModels.IndexViewModel;

namespace Zooplanet.Services
{
    public class ClasesService
    {
        public Repository<Clase> ClasesRepository { get; }
        public ClasesService(Repository<Clase> clasesRepository)
        {
            ClasesRepository = clasesRepository;
        }

        public IEnumerable<ClasesModel> GetClases()
        {
            return ClasesRepository.GetAll().Select(x => new ClasesModel
            {
                Id = x.Id,
                Nombre = x.Nombre ?? "",
                Descripcion = x.Descripcion ?? ""
            }).OrderBy(x => x.Nombre);
        }
    }
}
