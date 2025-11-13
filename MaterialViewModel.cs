using System;
using MaterialInventoryControlApp.Data;

namespace MaterialInventoryControlApp
{
      public class MaterialViewModel
    {
        public Material Material { get; }
        public string Name => Material.Name;
        public string TypeName => Material.Type?.TypeName ?? "Не указан";
        public decimal StockQuantity => Material.StockQuantity;
        public decimal MinStockQuantity => Material.MinStockQuantity;
        public decimal PackagingQuantity => Material.PackagingQuantity;
        public decimal UnitPrice => Material.UnitPrice;
        public string UnitOfMeasure => Material.UnitOfMeasure;

        public decimal BatchCost { get; }
        public bool NeedsReplenishment => StockQuantity < MinStockQuantity;
        public decimal RecommendedBatchQuantity { get; }
        public int PackagesNeeded { get; }

        public MaterialViewModel(Material material)
        {
            Material = material ?? throw new ArgumentNullException(nameof(material));
            (BatchCost, RecommendedBatchQuantity, PackagesNeeded) = CalculateRequiredBatch();
        }

        private (decimal cost, decimal quantity, int packages) CalculateRequiredBatch()
        {
            if (StockQuantity >= MinStockQuantity || PackagingQuantity <= 0)
                return (0m, 0m, 0);

            decimal deficit = MinStockQuantity - StockQuantity;
            int packages = (int)Math.Ceiling(deficit / PackagingQuantity);
            decimal quantity = packages * PackagingQuantity;
            decimal cost = Math.Max(0m, Math.Round(quantity * UnitPrice, 2));

            return (cost, quantity, packages);
        }
    }
}