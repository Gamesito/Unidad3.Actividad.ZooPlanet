using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography;
using Unidad_3___Actividad.Areas.Admin.Models;
using Unidad_3___Actividad.Areas.Usuario.Models;
using Unidad_3___Actividad.Models.Entities;
using Unidad_3___Actividad.Repositories;

namespace Unidad_3___Actividad.Services
{
    public class EspeciesService
    {
        //Inyeccion del repositorio 
        public EspeciesService(Repository<Especies> especiesRepository, IWebHostEnvironment hostEnvironment)
        {
            EspeciesRepository = especiesRepository;
            HostEnvironment = hostEnvironment;
        }
        public Repository<Especies> EspeciesRepository { get; }
        public IWebHostEnvironment HostEnvironment { get; }

        public EspeciesUsuarioViewModel GetEspeciesByClase(string nombre)
        {
            EspeciesUsuarioViewModel vm = new();

            vm.NombreClase = nombre;

            vm.ListaEspecies = EspeciesRepository.GetAll()
                .AsQueryable()
                .Where(e => e.IdClaseNavigation != null && e.IdClaseNavigation.Nombre == nombre).OrderBy(e => e.Especie)
                .Select(e => new EspecieModel
                {
                    Id = e.Id,
                    Nombre = e.Especie,
                    NombreClase = e.IdClaseNavigation.Nombre,
                });

            return vm;
        }

        public DetallesUsuarioViewModel GetEspecie(string nombre)
        {
            //me daba un error con el metodo Get() de mi repositorio 
            var especie = EspeciesRepository.Context.Especies.Include(e => e.IdClaseNavigation)
                .FirstOrDefault(e => e.Especie == nombre);

            if (especie == null)
            {
                throw new ArgumentException("No se encontraron los detalles de esa especie.");
            }
            DetallesUsuarioViewModel vm = new()
            {
                Id = especie.Id,
                Nombre = especie.Especie,
                NombreClase = especie.IdClaseNavigation?.Nombre ?? "",
                Habitat = especie.Habitat ?? "",
                Peso = especie.Peso,
                Tamaño = especie.Tamaño,
                Observaciones = especie.Observaciones ?? "",
            };
            return vm;
        }

        public IndexAdminViewModel GetEspeciesConClase()
        {
            IndexAdminViewModel vm = new();

            vm.ListaEspecies = EspeciesRepository.GetAll()
                .AsQueryable()
                .Where(e => e.IdClaseNavigation != null)
                .OrderBy(e => e.Especie)
                .Select(e => new EspecieModel
                {
                    Id = e.Id,
                    Nombre = e.Especie,
                    NombreClase = e.IdClaseNavigation.Nombre
                });

            return vm;
        }

        public AgregarAdminViewModel GetForAgregar()
        {
            return new AgregarAdminViewModel
            {
                Especie = "",
                IdClase = null,
                Habitat = "",
                Peso = null,
                Tamaño = null,
                Observaciones = "",
                Imagen = null
            };
        }
        public void Agregar(AgregarAdminViewModel viewModel)
        {
            var nuevaEspecie = new Especies
            {
                Especie = viewModel.Especie,
                IdClase = viewModel.IdClase,
                Habitat = viewModel.Habitat,
                Peso = viewModel.Peso,
                Tamaño = viewModel.Tamaño,
                Observaciones = viewModel.Observaciones,
            };
            EspeciesRepository.Insert(nuevaEspecie);

            var id = nuevaEspecie.Id; //El valor del autoincrementable. EF lo trajo.

            if (viewModel.Imagen != null)
            {
                AgregarImagen(viewModel.Imagen, id);
            }
            else
            {
                UsarImagenPorDefecto(id);
            }
        }

        public EditarAdminViewModel GetForEditar(int id)
        {
            var entidad = EspeciesRepository.Get(id);

            if (entidad == null)
            {
                throw new ArgumentException("Especie no encontrada.");
            }

            return new EditarAdminViewModel
            {
                Especie = entidad.Especie,
                IdClase = entidad.IdClase,
                Habitat = entidad.Habitat,
                Peso = entidad.Peso,
                Tamaño = entidad.Tamaño,
                Observaciones = entidad.Observaciones
            };
        }

        public void Editar(EditarAdminViewModel viewModel)
        {
            var entidad = EspeciesRepository.Get(viewModel.Id);

            if (entidad != null)
            {
                entidad.Especie = viewModel.Especie;
                entidad.IdClase = viewModel.IdClase;
                entidad.Habitat = viewModel.Habitat;
                entidad.Peso = viewModel.Peso;
                entidad.Tamaño = viewModel.Tamaño;
                entidad.Observaciones = viewModel.Observaciones;

                EspeciesRepository.Update(entidad);
            }
            if (viewModel.Imagen != null)
            {
                AgregarImagen(viewModel.Imagen, entidad.Id);

            }
        }

        public EliminarAdminViewModel GetForEliminar(int id)
        {
            var entidad = EspeciesRepository.Get(id);
            if (entidad == null)
            {
                throw new ArgumentException("Especie no encontrada.");
            }

            return new EliminarAdminViewModel
            {
                Id = entidad.Id,
                Nombre = entidad.Especie,
                NombreClase = entidad.IdClaseNavigation?.Nombre ?? ""
            };
        }

        public void Eliminar(int id)
        {
            var entidad = EspeciesRepository.Get(id);

            if (entidad != null)
            {
                EspeciesRepository.Delete(entidad);
            }

            var rutaImagen = Path.Combine(HostEnvironment.WebRootPath, "img_frutas", $"{id}.jpg");

            if (File.Exists(rutaImagen))
            {
                File.Delete(rutaImagen);
            }
        }

        public void AgregarImagen(IFormFile archivo, int idEspecie)
        {
            if (archivo.Length > 1024 * 1024 * 2)//2MB
            {
                throw new ArgumentException("Seleccione una imagen de 2MB o menos.");
            }

            if (archivo.ContentType != "image/jpeg") //MIME TYPE
            {
                throw new ArgumentException("Selecciones una imagen JPEG o JPG");
            }


            var ruta = HostEnvironment.WebRootPath + $"/especies/{idEspecie}.jpg";
            Directory.CreateDirectory("wwwroot/especies/");
            var file = File.Create(ruta);
            archivo.CopyTo(file);
            file.Close();
        }

        private void UsarImagenPorDefecto(int idEspecie)
        {
            var rutaDefecto = Path.Combine(HostEnvironment.WebRootPath, "especies", "no-disponible.png");
            var rutaDestino = Path.Combine(HostEnvironment.WebRootPath, "especies", $"{idEspecie}.jpg");
            Directory.CreateDirectory(Path.GetDirectoryName(rutaDestino)!);

            if (File.Exists(rutaDefecto))
            {
                File.Copy(rutaDefecto, rutaDestino, true);
            }
        }

    }
}
