using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Zooplanet.Areas.Admin.Models.ViewModels;
using Zooplanet.Models.Entities;
using Zooplanet.Models.ViewModels;
using Zooplanet.Repositories;
using static Zooplanet.Areas.Admin.Models.ViewModels.IndexViewModel;
using static Zooplanet.Models.ViewModels.ClaseViewModel;

namespace Zooplanet.Services
{
    public class EspeciesService
    {
        public Repository<Especies> EspeciesRepository { get; }
        public Repository<Clase> ClaseRepository { get; }
        public IWebHostEnvironment webHostEnv { get; }
        public EspeciesService(Repository<Especies> especiesRepository, Repository<Clase> claseRepository, IWebHostEnvironment webHostEnv)
        {
            EspeciesRepository = especiesRepository;
            ClaseRepository = claseRepository;
            this.webHostEnv = webHostEnv;
        }

        public IEnumerable<GestionEspecies> GetEspecies()
        {
            var vm = EspeciesRepository.GetAll().AsQueryable().Select(x => new GestionEspecies
            {
                Id = x.Id,
                Especie = x.Especie,
                Clase = x.IdClaseNavigation != null ? x.IdClaseNavigation.Nombre ?? "" : ""
            }).OrderBy(x => x.Especie);
            return vm;
        }
        public IEnumerable<EspeciesModel> GetEspeciesPorClase(string id)
        {
            return EspeciesRepository.GetAll().AsQueryable().Where(x => x.IdClaseNavigation != null && x.IdClaseNavigation.Nombre == id).Select(x => new EspeciesModel
            {
                Id = x.Id,
                Especie = x.Especie
            }).OrderBy(x => x.Especie);
        }
        public DetallesViewModel? DetallesEspecie(int id)
        {
            return EspeciesRepository.GetAll().AsQueryable().Where(x => x.Id == id).Select(x => new DetallesViewModel
            {
                Id = x.Id,
                IdClase = x.IdClase,
                Especie = x.Especie,
                Clase = x.IdClaseNavigation != null ? x.IdClaseNavigation.Nombre ?? "" : "",
                Habitat = x.Habitat ?? "",
                Peso = x.Peso ?? 0,
                Tamaño = x.Tamaño ?? 0,
                Observaciones = x.Observaciones ?? ""
            }).FirstOrDefault();
        }
        
        public void Agregar(AgregarViewModel vm)
        {
            Especies especie = new()
            {
                Especie = vm.Nombre,
                IdClase = ClaseRepository.GetAll().Where(x => x.Nombre == vm.Clase).Select(x => x.Id).FirstOrDefault(),
                Habitat = vm.Habitat,
                Peso = vm.Peso,
                Tamaño = vm.Tamaño,
                Observaciones = vm.Observaciones
            };
            EspeciesRepository.Insert(especie);
            if (vm.Imagen is not null)
                AgregarImagen(vm.Imagen, especie.Id);
        }

        public void Editar(EditarViewModel vm)
        {
            var especie = EspeciesRepository.Get(vm.Id);
            if (especie is not null)
            {
                especie.Especie = vm.Nombre;
                especie.IdClase = ClaseRepository.GetAll().Where(x => x.Nombre == vm.Clase).Select(x => x.Id).FirstOrDefault();
                especie.Habitat = vm.Habitat;
                especie.Peso = vm.Peso;
                especie.Tamaño = vm.Tamaño;
                especie.Observaciones = vm.Observaciones;
                EspeciesRepository.Update(especie);
            }
            if (vm.Imagen is not null)
                AgregarImagen(vm.Imagen, vm.Id);
        }
        public EditarViewModel? GetForEditar(int id)
        {
            return EspeciesRepository.GetAll().AsQueryable().Where(x => x.Id == id).Select(x => new EditarViewModel
            {
                Id = x.Id,
                Nombre = x.Especie,
                Clase = x.IdClaseNavigation != null ? x.IdClaseNavigation.Nombre ?? "" : "",
                Habitat = x.Habitat ?? "",
                Peso = x.Peso ?? 0,
                Tamaño = x.Tamaño ?? 0,
                Observaciones = x.Observaciones ?? ""
            }).FirstOrDefault();
        }

        public void Eliminar(int id)
        {
            var entidad = EspeciesRepository.Get(id);
            if (entidad is null)
                return;

            EspeciesRepository.Delete(entidad.Id);

            var rutaImagen = Path.Combine(webHostEnv.WebRootPath, "especies", $"{id}.jpg");
            if (File.Exists(rutaImagen))
                File.Delete(rutaImagen);
        }
        public EliminarViewModel? GetForEliminar(int id)
        {
            return EspeciesRepository.GetAll().AsQueryable().Where(x => x.Id == id).Select(x => new EliminarViewModel
            {
                Id = x.Id,
                Nombre = x.Especie,
                Clase = x.IdClaseNavigation != null ? x.IdClaseNavigation.Nombre ?? "" : ""
            }).FirstOrDefault();
        }

        public void AgregarImagen(IFormFile archivo, int id)
        {
            if (archivo.Length > 1024 * 1024 * 2)
                throw new ArgumentException("Seleccione una imagen de 2MB o menos.");

            if (archivo.ContentType != "image/jpeg")
                throw new ArgumentException("Selecciones una imagen JPEG o JPG");


            var ruta = webHostEnv.WebRootPath + $"/especies/{id}.jpg";
            var file = File.Create(ruta);
            archivo.CopyTo(file);
            file.Close();
        }
    }
}
