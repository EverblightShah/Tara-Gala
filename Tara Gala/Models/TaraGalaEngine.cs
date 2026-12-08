using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace Tara_Gala.Models
{
    // ---------------------------------------------------------------
    //  MODELS (From your console code)
    // ---------------------------------------------------------------
    public enum Category { Food, Tambayan, Activity }

    public class Place
    {
        public string Name { get; }
        public Category Category { get; }
        public decimal PerPerson { get; }   // cost every participant pays
        public decimal Fixed { get; }       // one-time cost for the whole group

        public Place(string name, Category category, decimal perPerson, decimal fixedCost = 0m)
        {
            Name = name;
            Category = category;
            PerPerson = perPerson;
            Fixed = fixedCost;
        }

        public decimal CostFor(int participants) => PerPerson * participants + Fixed;

        public override string ToString() => Name;
    }

    public class HangoutPlan
    {
        public List<Place> Items { get; }
        public decimal Total { get; }
        public decimal PerPerson { get; }

        public HangoutPlan(List<Place> items, int participants)
        {
            Items = items;
            Total = items.Sum(p => p.CostFor(participants));
            PerPerson = participants > 0 ? Total / participants : 0m;
        }

        public string Describe(string separator) => string.Join(separator, Items.Select(i => i.Name));
    }

    // ---------------------------------------------------------------
    //  MATH ENGINE (Exact formulas & step-by-step explanations)
    // ---------------------------------------------------------------
    public static class MathEngine
    {
        public static BigInteger Factorial(int n)
        {
            if (n < 0) throw new ArgumentOutOfRangeException(nameof(n), "n must be >= 0");
            BigInteger result = BigInteger.One;
            for (int i = 2; i <= n; i++) result *= i;
            return result;
        }

        // P(n,r) = n! / (n-r)!
        public static BigInteger Permutation(int n, int r)
        {
            if (n < 0 || r < 0 || r > n) return BigInteger.Zero;
            return Factorial(n) / Factorial(n - r);
        }

        // C(n,r) = n! / (r! (n-r)!)
        public static BigInteger Combination(int n, int r)
        {
            if (n < 0 || r < 0 || r > n) return BigInteger.Zero;
            return Factorial(n) / (Factorial(r) * Factorial(n - r));
        }

        // n1 x n2 x ... x nk
        public static BigInteger CountingPrinciple(IEnumerable<int> sizes)
        {
            BigInteger result = BigInteger.One;
            bool any = false;
            foreach (int s in sizes)
            {
                any = true;
                if (s <= 0) return BigInteger.Zero;
                result *= s;
            }
            return any ? result : BigInteger.Zero;
        }

        public static string ExplainPermutation(int n, int r)
        {
            return $"P({n},{r}) = {n}! / ({n}-{r})! = {Factorial(n)} / {Factorial(n - r)} = {Permutation(n, r)}";
        }

        public static string ExplainCombination(int n, int r)
        {
            return $"C({n},{r}) = {n}! / ({r}! x ({n}-{r})!) = {Factorial(n)} / ({Factorial(r)} x {Factorial(n - r)}) = {Combination(n, r)}";
        }

        public static string ExplainCounting(List<int> sizes)
        {
            return string.Join(" x ", sizes) + " = " + CountingPrinciple(sizes);
        }
    }

    // ---------------------------------------------------------------
    //  GENERATORS (Exact Product, Combinations, Permutations)
    // ---------------------------------------------------------------
    public static class Generator
    {
        public static List<List<Place>> Product(List<List<Place>> groups)
        {
            var result = new List<List<Place>>();
            if (groups.Count == 0 || groups.Any(g => g.Count == 0)) return result;

            IEnumerable<List<Place>> acc = new List<List<Place>> { new List<Place>() };
            foreach (var group in groups)
            {
                acc = acc.SelectMany(prefix => group,
                                     (prefix, item) => new List<Place>(prefix) { item }).ToList();
            }
            return acc.ToList();
        }

        public static List<List<Place>> Combinations(List<Place> pool, int r)
        {
            var result = new List<List<Place>>();
            if (r < 1 || r > pool.Count) return result;

            void Recurse(int start, List<Place> current)
            {
                if (current.Count == r)
                {
                    result.Add(new List<Place>(current));
                    return;
                }
                for (int i = start; i < pool.Count; i++)
                {
                    current.Add(pool[i]);
                    Recurse(i + 1, current);
                    current.RemoveAt(current.Count - 1);
                }
            }

            Recurse(0, new List<Place>());
            return result;
        }

        public static List<List<Place>> Permutations(List<Place> pool, int r)
        {
            var result = new List<List<Place>>();
            if (r < 1 || r > pool.Count) return result;
            var used = new bool[pool.Count];

            void Recurse(List<Place> current)
            {
                if (current.Count == r)
                {
                    result.Add(new List<Place>(current));
                    return;
                }
                for (int i = 0; i < pool.Count; i++)
                {
                    if (used[i]) continue;
                    used[i] = true;
                    current.Add(pool[i]);
                    Recurse(current);
                    current.RemoveAt(current.Count - 1);
                    used[i] = false;
                }
            }

            Recurse(new List<Place>());
            return result;
        }
    }

    // ---------------------------------------------------------------
    //  PLANNER (Exact Evaluation, Ranking & Budget Filter)
    // ---------------------------------------------------------------
    public static class Planner
    {
        public static List<HangoutPlan> Evaluate(List<List<Place>> raw, int participants)
        {
            return raw.Select(items => new HangoutPlan(items, participants)).ToList();
        }

        public static List<HangoutPlan> Rank(IEnumerable<HangoutPlan> options)
        {
            return options.OrderBy(o => o.Total).ThenBy(o => o.Describe(",")).ToList();
        }

        public static bool WithinBudget(HangoutPlan option, decimal budget) => option.Total <= budget;
    }

    // ---------------------------------------------------------------
    //  CATALOG (Your exact catalog — edit prices/names anytime here)
    // ---------------------------------------------------------------
    public static class Catalog
    {
        public static List<Place> Load() => new List<Place>
        {
            // FOOD SPOTS (price per person)
            new Place("Canteen rice meal",        Category.Food,      60m),
            new Place("Street food stall",        Category.Food,      40m),
            new Place("Milk tea stand",           Category.Food,      70m),
            new Place("Snack / fishball cart",    Category.Food,      25m),

            // TAMBAYAN (usually free; fixed cost if any)
            new Place("Open field / oval",        Category.Tambayan,   0m),
            new Place("Library lobby",            Category.Tambayan,   0m),
            new Place("Covered court bench area", Category.Tambayan,   0m),

            // ACTIVITIES
            new Place("Study session",            Category.Activity,   0m),
            new Place("Card / board games",       Category.Activity,   0m, 20m),
            new Place("Photo walk",               Category.Activity,   0m),
            new Place("Printing / photocopy",     Category.Activity,   2m, 10m),
        };
    }

    // ---------------------------------------------------------------
    //  TEST RUNNER (Your 11 test cases exposed for UI display)
    // ---------------------------------------------------------------
    public record TestCaseResult(string Name, string Expected, string Actual, bool Passed);

    public static class TestRunner
    {
        public static List<TestCaseResult> RunAll()
        {
            var results = new List<TestCaseResult>();
            void Check(string name, string expected, string actual)
            {
                results.Add(new TestCaseResult(name, expected, actual, expected == actual));
            }

            var a = new Place("A", Category.Food, 50m);
            var b = new Place("B", Category.Food, 30m);
            var c = new Place("C", Category.Tambayan, 0m);
            var d = new Place("D", Category.Activity, 0m, 20m);
            var e = new Place("E", Category.Activity, 10m, 0m);
            var pool = new List<Place> { a, b, c, d, e };

            Check("TC1 P(5,3) formula", "60", MathEngine.Permutation(5, 3).ToString());
            Check("TC2 C(5,3) formula", "10", MathEngine.Combination(5, 3).ToString());
            Check("TC3 FCP 3 x 4 x 2", "24", MathEngine.CountingPrinciple(new[] { 3, 4, 2 }).ToString());
            Check("TC4a Generated permutations of 5 choose 3", "60", Generator.Permutations(pool, 3).Count.ToString());
            Check("TC4b Generated combinations of 5 choose 3", "10", Generator.Combinations(pool, 3).Count.ToString());

            var opt = new HangoutPlan(new List<Place> { a, d }, 4);
            Check("TC5 Total expense (4 people)", "220.00", opt.Total.ToString("F2"));
            Check("TC5b Budget per person", "55.00", opt.PerPerson.ToString("F2"));
            Check("TC6 Boundary budget = total (220)", "True", Planner.WithinBudget(opt, 220m).ToString());
            Check("TC6b One peso short (219.99)", "False", Planner.WithinBudget(opt, 219.99m).ToString());
            Check("TC7 Minimum C(1,1)", "1", MathEngine.Combination(1, 1).ToString());
            Check("TC7b Minimum P(1,1)", "1", MathEngine.Permutation(1, 1).ToString());
            Check("TC8 Invalid C(3,5)", "0", MathEngine.Combination(3, 5).ToString());
            Check("TC8b Invalid P(3,5)", "0", MathEngine.Permutation(3, 5).ToString());
            Check("TC9 Maximum C(10,5)", "252", MathEngine.Combination(10, 5).ToString());
            Check("TC9b Maximum P(10,5)", "30240", MathEngine.Permutation(10, 5).ToString());

            var ranked = Planner.Rank(Planner.Evaluate(Generator.Combinations(pool, 2), 2));
            bool sorted = true;
            for (int i = 1; i < ranked.Count; i++)
                if (ranked[i - 1].Total > ranked[i].Total) sorted = false;
            Check("TC10 Ranking is cheapest first", "True", sorted.ToString());

            var groups = new List<List<Place>>
            {
                new List<Place> { a, b },
                new List<Place> { c },
                new List<Place> { d, e }
            };
            Check("TC11 FCP generated 2 x 1 x 2", "4", Generator.Product(groups).Count.ToString());

            return results;
        }
    }

    // ---------------------------------------------------------------
    //  WEB UI VIEWMODEL
    // ---------------------------------------------------------------
    public enum PlannerMode
    {
        CountingPrinciple = 2,
        Combination = 3,
        Permutation = 4
    }

    public class TaraGalaViewModel
    {
        // Inputs
        public PlannerMode Mode { get; set; } = PlannerMode.CountingPrinciple;
        public decimal Budget { get; set; } = 250m;
        public int Participants { get; set; } = 5;
        public int StopsR { get; set; } = 3;
        public List<int> SelectedIndices { get; set; } = new();
        public bool ShowTestCases { get; set; } = false;

        // Catalog
        public List<Place> CatalogItems { get; set; } = new();

        // Step-by-Step Outputs (mirrors Program.ShowResults)
        public string Step1Title { get; set; } = string.Empty;
        public string Step1Formula { get; set; } = string.Empty;
        public string Separator { get; set; } = " + ";

        public int TotalGeneratedCount { get; set; }
        public List<HangoutPlan> WithinBudgetOptions { get; set; } = new();
        public List<HangoutPlan> OverBudgetOptions { get; set; } = new();
        public List<TestCaseResult> TestResults { get; set; } = new();

        public string? ErrorMessage { get; set; }
    }
}
