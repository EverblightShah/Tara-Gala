using System.Numerics;
using Tara_Gala.Models;

namespace Tara_Gala.Services
{
    public class GalaPlannerService
    {
        private readonly List<HangoutOption> _catalog =
        [
            new() { Id = 1, Name = "Street Food", Category = SpotCategory.FoodSpot, Price = 120m, IsPerPerson = true },
            new() { Id = 2, Name = "Canteen Lunch", Category = SpotCategory.FoodSpot, Price = 180m, IsPerPerson = true },
            new() { Id = 3, Name = "Oval", Category = SpotCategory.Tambayan, Price = 0m, IsPerPerson = false },
            new() { Id = 4, Name = "Main Library Garden", Category = SpotCategory.Tambayan, Price = 0m, IsPerPerson = false },
            new() { Id = 5, Name = "Stargazing", Category = SpotCategory.Activity, Price = 50m, IsPerPerson = false },
            new() { Id = 6, Name = "Campus Walk", Category = SpotCategory.Activity, Price = 100m, IsPerPerson = true }
        ];

        public List<HangoutOption> GetPupMainCatalog() => _catalog.ToList();

        public void ComputePlans(GalaPageViewModel model)
        {
            model.Catalog = GetPupMainCatalog();
            model.ErrorMessage = null;

            if (model.Participants < 1)
            {
                model.ErrorMessage = "Participants must be at least 1.";
                return;
            }

            var selected = model.Catalog
                .Where(option => model.SelectedOptionIds.Contains(option.Id))
                .ToList();

            model.PoolCountN = selected.Count;
            model.SelectCountR = Math.Clamp(model.SelectCountR, 0, model.PoolCountN);

            model.FoodCount = selected.Count(option => option.Category == SpotCategory.FoodSpot);
            model.TambayanCount = selected.Count(option => option.Category == SpotCategory.Tambayan);
            model.ActivityCount = selected.Count(option => option.Category == SpotCategory.Activity);
            model.FcpTotalCombinations = (BigInteger)model.FoodCount * model.TambayanCount * model.ActivityCount;

            model.AffordableFcpPackages = BuildFcpPackages(selected, model.Budget, model.Participants);
            model.AffordableCustomItineraries = model.OrderMatters
                ? BuildPermutationPackages(selected, model.SelectCountR, model.Budget, model.Participants)
                : BuildCombinationPackages(selected, model.SelectCountR, model.Budget, model.Participants);

            model.SelectionCount = model.OrderMatters
                ? Permutations(selected.Count, model.SelectCountR)
                : Combinations(selected.Count, model.SelectCountR);
            model.FormulaBreakdown = model.OrderMatters
                ? $"N = {selected.Count}, r = {model.SelectCountR}, nPr = {model.SelectionCount}"
                : $"N = {selected.Count}, r = {model.SelectCountR}, nCr = {model.SelectionCount}";
        }

        private static List<GeneratedPackage> BuildFcpPackages(List<HangoutOption> selected, decimal budget, int participants)
        {
            var foods = selected.Where(option => option.Category == SpotCategory.FoodSpot);
            var tambayans = selected.Where(option => option.Category == SpotCategory.Tambayan);
            var activities = selected.Where(option => option.Category == SpotCategory.Activity);

            var packages = from food in foods
                           from tambayan in tambayans
                           from activity in activities
                           let items = new List<HangoutOption> { food, tambayan, activity }
                           let total = CalculateTotal(items, participants)
                           where total <= budget
                           select new GeneratedPackage
                           {
                               Items = items,
                               TotalCost = total,
                               CostPerPerson = total / participants,
                               FitsBudget = true
                           };

            return packages
                .OrderBy(package => package.TotalCost)
                .ThenBy(package => package.Items[0].Name)
                .ToList();
        }

        private static List<GeneratedPackage> BuildCombinationPackages(List<HangoutOption> selected, int r, decimal budget, int participants)
        {
            var packages = new List<GeneratedPackage>();
            GenerateCombinations(selected, r, 0, [], packages, budget, participants);
            return packages.OrderBy(package => package.TotalCost).ToList();
        }

        private static void GenerateCombinations(List<HangoutOption> selected, int r, int start, List<HangoutOption> items, List<GeneratedPackage> packages, decimal budget, int participants)
        {
            if (items.Count == r)
            {
                AddAffordablePackage(items, packages, budget, participants);
                return;
            }

            for (var i = start; i < selected.Count; i++)
            {
                items.Add(selected[i]);
                GenerateCombinations(selected, r, i + 1, items, packages, budget, participants);
                items.RemoveAt(items.Count - 1);
            }
        }

        private static List<GeneratedPackage> BuildPermutationPackages(List<HangoutOption> selected, int r, decimal budget, int participants)
        {
            var packages = new List<GeneratedPackage>();
            GeneratePermutations(selected, r, [], packages, budget, participants);
            return packages.OrderBy(package => package.TotalCost).ToList();
        }

        private static void GeneratePermutations(List<HangoutOption> available, int r, List<HangoutOption> items, List<GeneratedPackage> packages, decimal budget, int participants)
        {
            if (items.Count == r)
            {
                AddAffordablePackage(items, packages, budget, participants);
                return;
            }

            foreach (var option in available.Where(option => !items.Contains(option)))
            {
                items.Add(option);
                GeneratePermutations(available, r, items, packages, budget, participants);
                items.RemoveAt(items.Count - 1);
            }
        }

        private static void AddAffordablePackage(List<HangoutOption> items, List<GeneratedPackage> packages, decimal budget, int participants)
        {
            var total = CalculateTotal(items, participants);
            if (total <= budget)
            {
                packages.Add(new GeneratedPackage
                {
                    Items = items.ToList(),
                    TotalCost = total,
                    CostPerPerson = total / participants,
                    FitsBudget = true
                });
            }
        }

        private static decimal CalculateTotal(List<HangoutOption> items, int participants)
        {
            return items.Sum(option => option.IsPerPerson ? option.Price * participants : option.Price);
        }

        private static BigInteger Combinations(int n, int r)
        {
            if (r < 0 || r > n)
            {
                return BigInteger.Zero;
            }

            r = Math.Min(r, n - r);
            BigInteger result = 1;
            for (var i = 1; i <= r; i++)
            {
                result = result * (n - r + i) / i;
            }
            return result;
        }

        private static BigInteger Permutations(int n, int r)
        {
            if (r < 0 || r > n)
            {
                return BigInteger.Zero;
            }

            BigInteger result = 1;
            for (var i = 0; i < r; i++)
            {
                result *= n - i;
            }
            return result;
        }
    }
}
