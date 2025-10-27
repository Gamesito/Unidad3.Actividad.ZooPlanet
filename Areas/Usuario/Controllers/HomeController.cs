using Microsoft.AspNetCore.Mvc;
using Unidad_3___Actividad.Services;

namespace Unidad_3___Actividad.Areas.Usuario.Controllers
{
    [Area("Usuario")]

    public class HomeController : Controller
    {
        public HomeController(EspeciesService especiesService, ClasesService clasesService)
        {
            EspeciesService = especiesService;
            ClasesService = clasesService;
        }
        public EspeciesService EspeciesService { get; }
        public ClasesService ClasesService { get; }

        public IActionResult Index()
        {
            var vm = ClasesService.GetClases();
            return View(vm);
        }

        public IActionResult Clases(string id)
        {
            if (id != null)
            {
                var vm = EspeciesService.GetEspeciesByClase(id);
                return View(vm);
            }
            else
            {
                return RedirectToAction("Index");
            }
        }

        public IActionResult Detalles(string id)
        {
            if (id != null)
            {
                var vm = EspeciesService.GetEspecie(id);
                return View(vm);
            }
            else
            {
                return RedirectToAction("Index");
            }
        }
    }
}
