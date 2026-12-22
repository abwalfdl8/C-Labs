using System;

namespace Day7_Part2
{
    abstract class Product
    {
        public string Name { get; set; }
        public decimal Price { get; set; }

        public virtual void DisplayPrice()
        {
            Console.WriteLine($"{Name} costs {Price:C}");
        }

        public abstract void ApplyDiscount(decimal percent);

        #region Discount Calculation Optimization

        // Change: Put the discount formula in one method.
        // Learning: Reuse one method instead of repeating the formula.
        protected decimal CalculateDiscountedPrice(decimal percent)
        {
            return Price - (Price * percent) / 100;
        }

        #endregion
    }

    class Electronics : Product
    {
        public override void ApplyDiscount(decimal percent)
        {
            #region Original Calculation

            // Old formula:
            // decimal discountedPrice = Price - (Price * percent) / 100;

            #endregion

            #region Optimized Calculation

            decimal discountedPrice = CalculateDiscountedPrice(percent);

            #endregion

            Console.WriteLine($"{Name} electronics discounted price: {discountedPrice:C}");
        }

        public sealed override void DisplayPrice()
        {
            Console.WriteLine($"{Name} costs {Price:C}");
        }
    }

    class Clothing : Product
    {
        public override void ApplyDiscount(decimal percent)
        {
            decimal clothingPercent = percent + 5;

            #region Original Calculation

            // Old formula:
            // decimal discountedPrice = Price - (Price * clothingPercent) / 100;

            #endregion

            #region Optimized Calculation

            decimal discountedPrice = CalculateDiscountedPrice(clothingPercent);

            #endregion

            Console.WriteLine($"{Name} clothing discounted price: {discountedPrice:C}");
        }
    }

    class SpecialOfferProduct : Product
    {
        public override void ApplyDiscount(decimal percent)
        {
            decimal specialPercent = percent + 10;

            #region Original Calculation

            // Old formula:
            // decimal discountedPrice = Price - (Price * specialPercent) / 100;

            #endregion

            #region Optimized Calculation

            decimal discountedPrice = CalculateDiscountedPrice(specialPercent);

            #endregion

            Console.WriteLine($"{Name} special offer discounted price: {discountedPrice:C}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Product[] products =
            {
                new Electronics { Name = "Laptop", Price = 20000m },
                new Clothing { Name = "Jacket", Price = 1500m },
                new SpecialOfferProduct { Name = "Headphones", Price = 3000m }
            };

            foreach (Product product in products)
            {
                product.DisplayPrice();
                product.ApplyDiscount(12);
                Console.WriteLine();
            }
        }
    }
}