using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Numerics;
using Microsoft.AspNetCore.Mvc;
using Tara_Gala.Models;

namespace Tara_Gala.Controllers
{
    public class HomeController : Controller
    {
        private const int MaxGenerate = 200000;

        [HttpGet]
        public IActionResult Index()
        {
            var catalog = Catalog.Load();
            var model = new TaraGalaViewModel
            {
                Mode = PlannerMode.CountingPrinciple,
                Budget = 250m,
                Participants = 5,
                StopsR = 3,
                SelectedIndices = Enumerable.Range(0, catalog.Count).ToList(),
                CatalogItems = catalog
            };

            ExecutePlanner(model);
            return View(model);
        }

        [HttpPost]
        public IActionResult Index(TaraGalaViewModel model, string? actionType)
        {
            model.CatalogItems = Catalog.Load();

            if (actionType == "runTests")
            {
                model.ShowTestCases = true;
                model.TestResults = TestRunner.RunAll();
            }

            ExecutePlanner(model);
            return View(model);
        }

        private void ExecutePlanner(TaraGalaViewModel model)
        {
            if (model.Budget < 0m)
            {
                model.ErrorMessage = "Available budget must be >= P0.00.";
                return;
            }
            if (model.Participants < 1 || model.Participants > 1000)
            {
                model.ErrorMessage = "Participants must be between 1 and 1,000.";
                return;
            }

            var pool = model.SelectedIndices
                .Where(idx => idx >= 0 && idx < model.CatalogItems.Count)
                .Distinct()
                .Select(idx => model.CatalogItems[idx])
                .ToList();

            if (pool.Count == 0)
            {
                model.ErrorMessage = "Nothing selected. Check at least one food spot, tambayan, or activity.";
                return;
            }

            List<List<Place>> raw;

            if (model.Mode == PlannerMode.CountingPrinciple)
            {
                var groups = new List<List<Place>>();
                foreach (Category cat in Enum.GetValues(typeof(Category)))
                {
                    var chosen = pool.Where(p => p.Category == cat).ToList();
                    if (chosen.Count > 0) groups.Add(chosen);
                }

                var sizes = groups.Select(g => g.Count).ToList();
                model.Step1Title = "STEP 1 - Fundamental Counting Principle";
                model.Step1Formula = MathEngine.ExplainCounting(sizes);
                model.Separator = " + ";

                BigInteger count = MathEngine.CountingPrinciple(sizes);
                if (count > MaxGenerate)
                {
                    model.ErrorMessage = $"Too many options to list ({count}). Select fewer items.";
                    return;
                }

                raw = Generator.Product(groups);
            }
            else
            {
                bool ordered = model.Mode == PlannerMode.Permutation;
                int n = pool.Count;
                if (model.StopsR < 1 || model.StopsR > n)
                {
                    model.ErrorMessage = $"Stops (r) must be between 1 and {n} (total selected items).";
                    return;
                }

                int r = model.StopsR;
                BigInteger count = ordered ? MathEngine.Permutation(n, r) : MathEngine.Combination(n, r);

                model.Step1Title = ordered
                    ? "STEP 1 - Permutation (order matters / itinerary)"
                    : "STEP 1 - Combination (order does NOT matter)";
                model.Step1Formula = ordered
                    ? MathEngine.ExplainPermutation(n, r)
                    : MathEngine.ExplainCombination(n, r);
                model.Separator = ordered ? "  →  " : " + ";

                if (count > MaxGenerate)
                {
                    model.ErrorMessage = $"Too many options to list ({count}). Choose fewer places or a smaller r.";
                    return;
                }

                raw = ordered
                    ? Generator.Permutations(pool, r)
                    : Generator.Combinations(pool, r);
            }

            var evaluated = Planner.Rank(Planner.Evaluate(raw, model.Participants));
            model.TotalGeneratedCount = evaluated.Count;
            model.WithinBudgetOptions = evaluated.Where(o => Planner.WithinBudget(o, model.Budget)).ToList();
            model.OverBudgetOptions = evaluated.Where(o => !Planner.WithinBudget(o, model.Budget)).ToList();
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}