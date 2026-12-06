using System.Diagnostics;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Tara_Gala.Models;
using Tara_Gala.Services;

namespace Tara_Gala.Controllers
{
    public class HomeController : Controller
    {
        private readonly GalaPlannerService _planner = new();

        [HttpGet]
        public IActionResult Index()
        {
            var catalog = _planner.GetPupMainCatalog();
            var model = new GalaPageViewModel
            {
                Budget = 250m,
                Participants = 5,
                SelectedOptionIds = catalog.Select(x => x.Id).ToList(),
                SelectCountR = 2,
                OrderMatters = false
            };

            _planner.ComputePlans(model);
            return View(model);
        }

        [HttpPost]
        public IActionResult Index(GalaPageViewModel model)
        {
            _planner.ComputePlans(model);
            return View(model);
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}