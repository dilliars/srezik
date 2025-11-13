using System;
using MaterialInventoryControlApp.Data;
using Microsoft.EntityFrameworkCore;

namespace MaterialInventoryControlApp
{
    public static class ProductCalculator
    {
        public static int CalculateProduction(
            int productTypeId,
            int materialTypeId,
            int rawAmount,
            double param1,
            double param2)
        {
            if (rawAmount <= 0 || param1 <= 0 || param2 <= 0)
                return -1;

            try
            {
                using var ctx = new AppDbContext();

                var productType = ctx.ProductTypes.Find(productTypeId);
                var materialType = ctx.MaterialTypes.Find(materialTypeId);

                if (productType == null || materialType == null || materialType.LossPercentage == null)
                    return -1;

                double coefficient = (double)productType.Coefficient;
                double lossPercentage = (double)materialType.LossPercentage.Value;

                double requiredPerUnit = param1 * param2 * coefficient;

                double lossFactor = 1.0 + (lossPercentage / 100.0);
                double totalRequired = requiredPerUnit * lossFactor;

                double resultDouble = rawAmount / totalRequired;
                int result = (int)Math.Floor(resultDouble);

                return result > 0 ? result : 0;
            }
            catch
            {
                return -1;
            }
        }
    }
}