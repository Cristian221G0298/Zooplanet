using Microsoft.AspNetCore.Mvc;
using Zooplanet.Models.ViewModels;
using Zooplanet.Services;

namespace Zooplanet.Controllers
{
    public class HomeController : Controller
    {
        ClasesService clasesService;
        EspeciesService especiesService;
        public HomeController(ClasesService clasesService, EspeciesService especiesService)
        {
            this.clasesService = clasesService;
            this.especiesService = especiesService;
        }
        public IActionResult Index()
        {
            IndexViewModel vm = new();
            vm.Clases = clasesService.GetClases();
            return View(vm);
        }
        public IActionResult Clase(string id)
        {
            if (id is null)
                return RedirectToAction("Index");
            else
            {
                ClaseViewModel vm = new();
                vm.Especies = especiesService.GetEspeciesPorClase(id);
                vm.Clase = id;
                return View(vm);
            } 
        }
        public IActionResult Detalles(int id)
        {
            DetallesViewModel? vm = especiesService.DetallesEspecie(id);
            if(vm is not null)
                return View(vm);
            else
                return RedirectToAction("Index");
        }
    }
}
