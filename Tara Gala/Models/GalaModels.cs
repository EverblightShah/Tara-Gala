using System.Collections.Generic;
using System.Numerics;

namespace Tara_Gala.Models
{
    public enum SpotCategory
    {
        FoodSpot,
        Tambayan,
        Activity
    }

    public class HangoutOption
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public SpotCategory Category { get; set; }
        public decimal Price { get; set; }
        public bool IsPerPerson { get; set; } = true;
    }

    public class GeneratedPackage
    {
        public List<HangoutOption> Items { get; set; } = new();
        public decimal TotalCost { get; set; }
        public decimal CostPerPerson { get; set; }
        public bool FitsBudget { get; set; }
    }

    public class GalaPageViewModel
    {
        // User Inputs
        public decimal Budget { get; set; } = 250m;
        public int Participants { get; set; } = 5;
        public List<int> SelectedOptionIds { get; set; } = new();
        public int SelectCountR { get; set; } = 2; // r in nPr / nCr
        public bool OrderMatters { get; set; } = false; // true = Permutation (nPr), false = Combination (nCr)

        // Catalog for Checkboxes
        public List<HangoutOption> Catalog { get; set; } = new();

        // DS2 Computation Outputs
        public int FoodCount { get; set; }
        public int TambayanCount { get; set; }
        public int ActivityCount { get; set; }
        public BigInteger FcpTotalCombinations { get; set; }

        public int PoolCountN { get; set; }
        public BigInteger SelectionCount { get; set; }
        public string FormulaBreakdown { get; set; } = string.Empty;

        // Filtered & Ranked Results
        public List<GeneratedPackage> AffordableFcpPackages { get; set; } = new();
        public List<GeneratedPackage> AffordableCustomItineraries { get; set; } = new();
        public string? ErrorMessage { get; set; }
    }
}