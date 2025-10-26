using Microsoft.AspNetCore.Mvc;
using Zooplanet.Areas.Admin.Models.ViewModels;
using Zooplanet.Services;

namespace Zooplanet.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HomeController : Controller
    {
        EspeciesService especiesService;
        ClasesService clasesService;
        public HomeController(EspeciesService especiesService, ClasesService clasesService)
        {
            this.especiesService = especiesService;
            this.clasesService = clasesService;
        }
        public IActionResult Index()
        {
            IndexViewModel vm = new();
            vm.Especies = especiesService.GetEspecies();
            return View(vm);
        }
        [HttpGet]
        public IActionResult Agregar()
        {
            AgregarViewModel vm = new();
            vm.Clases = clasesService.GetClases().Select(x => x.Nombre);
            return View(vm);
        }
        [HttpPost]
        public IActionResult Agregar(AgregarViewModel vm)
        {
            if(!ModelState.IsValid)
                return View(vm);
            especiesService.Agregar(vm);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Editar(int id)
        {
            var vm = especiesService.GetForEditar(id);
            if(vm is not null)
                vm.Clases = clasesService.GetClases().Select(x => x.Nombre);
            return View(vm);
        }
        [HttpPost]
        public IActionResult Editar(EditarViewModel vm)
        {
            if(!ModelState.IsValid)
                return View(vm);
            especiesService.Editar(vm);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Eliminar(int id)
        {
            var vm = especiesService.GetForEliminar(id);
            if (vm is not null)
                return View(vm);
            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult Eliminar(EditarViewModel vm)
        {
            especiesService.Eliminar(vm.Id);
            return RedirectToAction("Index");
        }
    }
}
