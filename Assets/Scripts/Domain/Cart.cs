using System;
using System.Collections.Generic;
using System.Linq;

namespace C2Eat.Domain
{
    /// <summary>
    /// The dishes the user wants to order. Adding a dish that is already in the cart increases its quantity.
    /// </summary>
    public sealed class Cart
    {
        private readonly List<CartLine> lines = new List<CartLine>();

        public IReadOnlyList<CartLine> Lines => lines;
        public int ItemCount => lines.Sum(line => line.Quantity);
        public decimal Total => lines.Sum(line => line.Subtotal);
        public bool IsEmpty => lines.Count == 0;

        public void Add(Dish dish)
        {
            if (dish == null)
                throw new ArgumentNullException(nameof(dish));

            CartLine existing = lines.FirstOrDefault(line => line.Dish.Id == dish.Id);
            if (existing != null)
                existing.Increment();
            else
                lines.Add(new CartLine(dish));
        }

        /// <summary>Uses the new data (e.g. the price) of a dish that may be in the cart.</summary>
        /// <returns>False if the dish is not in the cart.</returns>
        public bool UpdateDish(Dish dish)
        {
            CartLine existing = lines.FirstOrDefault(line => line.Dish.Id == dish.Id);
            if (existing == null)
                return false;

            existing.Dish = dish;
            return true;
        }

        /// <returns>False if the dish is not in the cart.</returns>
        public bool RemoveDish(string dishId) => lines.RemoveAll(line => line.Dish.Id == dishId) > 0;

        public void Clear() => lines.Clear();
    }
}
