using System;
using System.Collections.Generic;
using StoreInventorySystem.Models;

namespace StoreInventorySystem.Services
{
    /// <summary>
    /// Calculates inventory statistics in C# (not in SQL) from a list of products:
    /// totals, average, standard deviation, min / max and a per-category breakdown.
    /// </summary>
    public class InventoryStatistics
    {
        private readonly List<Product> _products;

        // ---------- Results (read-only from outside: private set) ----------
        public int ProductCount { get; private set; }
        public int TotalQuantity { get; private set; }
        public decimal TotalInventoryValue { get; private set; }   // Σ (Price × Quantity)
        public decimal AveragePrice { get; private set; }          // Σ Price / n
        public decimal PriceStandardDeviation { get; private set; } // √( Σ (Price − Avg)² / n )
        public Product MostExpensiveProduct { get; private set; }
        public Product CheapestProduct { get; private set; }
        public Product HighestValueProduct { get; private set; }   // largest Price × Quantity
        public int LowStockCount { get; private set; }              // Quantity <= threshold
        public int OutOfStockCount { get; private set; }            // Quantity == 0
        public List<CategoryStatistic> CategoryBreakdown { get; private set; }

        // ---------- Constructor ----------
        public InventoryStatistics(List<Product> products)
        {
            if (products == null)
                throw new ArgumentNullException("products", "Product list cannot be null.");

            _products = products;
            CategoryBreakdown = new List<CategoryStatistic>();
            Calculate();
        }

        // ---------- Calculation ----------
        private void Calculate()
        {
            ProductCount = _products.Count;
            if (ProductCount == 0)
                return; // all results stay at zero / null

            decimal sumOfPrices = 0;
            Dictionary<string, CategoryStatistic> byCategory = new Dictionary<string, CategoryStatistic>();

            // Pass 1: totals, min / max, counters, grouping
            foreach (Product p in _products)
            {
                TotalQuantity += p.Quantity;
                TotalInventoryValue += p.TotalValue;
                sumOfPrices += p.Price;

                if (MostExpensiveProduct == null || p.Price > MostExpensiveProduct.Price)
                    MostExpensiveProduct = p;

                if (CheapestProduct == null || p.Price < CheapestProduct.Price)
                    CheapestProduct = p;

                if (HighestValueProduct == null || p.TotalValue > HighestValueProduct.TotalValue)
                    HighestValueProduct = p;

                if (p.IsLowStock) LowStockCount++;
                if (p.Quantity == 0) OutOfStockCount++;

                CategoryStatistic stat;
                if (!byCategory.TryGetValue(p.CategoryName, out stat))
                {
                    stat = new CategoryStatistic(p.CategoryName);
                    byCategory.Add(p.CategoryName, stat);
                }
                stat.AddProduct(p);
            }

            AveragePrice = sumOfPrices / ProductCount;

            // Pass 2: population standard deviation of prices
            double sumOfSquares = 0;
            foreach (Product p in _products)
            {
                double diff = (double)(p.Price - AveragePrice);
                sumOfSquares += diff * diff;
            }
            PriceStandardDeviation = (decimal)Math.Sqrt(sumOfSquares / ProductCount);

            // Percentage of the total inventory value for each category
            foreach (CategoryStatistic stat in byCategory.Values)
            {
                stat.SetPercentage(TotalInventoryValue);
                CategoryBreakdown.Add(stat);
            }

            // Sort categories by value (highest first)
            CategoryBreakdown.Sort((a, b) => b.TotalValue.CompareTo(a.TotalValue));
        }
    }

    /// <summary>Statistics for a single category (one row in the statistics grid).</summary>
    public class CategoryStatistic
    {
        public string CategoryName { get; private set; }
        public int ProductCount { get; private set; }
        public int TotalQuantity { get; private set; }
        public decimal TotalValue { get; private set; }
        public decimal PercentOfTotal { get; private set; }

        public CategoryStatistic(string categoryName)
        {
            CategoryName = categoryName;
        }

        internal void AddProduct(Product product)
        {
            ProductCount++;
            TotalQuantity += product.Quantity;
            TotalValue += product.TotalValue;
        }

        internal void SetPercentage(decimal grandTotal)
        {
            PercentOfTotal = grandTotal == 0 ? 0 : Math.Round(TotalValue * 100 / grandTotal, 2);
        }
    }
}
