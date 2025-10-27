using Microsoft.AspNetCore.Mvc;
using Unidad_3___Actividad.Areas.Admin.Models;
using Unidad_3___Actividad.Services;

namespace Unidad_3___Actividad.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HomeController : Controller
    {
        public HomeController(EspeciesService especiesService)
        {
            EspeciesService = especiesService;
        }

        public EspeciesService EspeciesService { get; }

        public IActionResult Index()
        {
            var vm = EspeciesService.GetEspeciesConClase();
            return View(vm);
        }

        [HttpGet]
        public IActionResult Agregar()
        {
            var vm = EspeciesService.GetForAgregar();
            return View(vm);
        }

        [HttpPost]
        public IActionResult Agregar(AgregarAdminViewModel viewModel)
        {
            if(!ModelState.IsValid)
            {
                return View(viewModel);
            }

            EspeciesService.Agregar(viewModel);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Editar(int id)
        {
            var vm = EspeciesService.GetForEditar(id);
            return View(vm);
        }

        [HttpPost]
        public IActionResult Editar(EditarAdminViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            EspeciesService.Editar(viewModel);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Eliminar(int id)
        {
            var vm = EspeciesService.GetForEliminar(id);
            return View(vm);
        }

        [HttpPost]
        public IActionResult Eliminar(int id)
        {

            EspeciesService.Eliminar(id);
            return RedirectToAction("Index");
        }
    }
}
