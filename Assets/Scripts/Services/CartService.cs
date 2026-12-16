using System;
using C2Eat.Domain;

namespace C2Eat.Services
{
    /// <summary>
    /// Holds the current cart and notifies listeners whenever it changes.
    /// The cart lives in memory only, so it is reset when the app closes.
    /// </summary>
    public sealed class CartService
    {
        public Cart Cart { get; } = new Cart();

        public event Action Changed;

        public void Add(Dish dish)
        {
            Cart.Add(dish);
            Changed?.Invoke();
        }

        /// <summary>Call after the restaurant edits a dish, so the cart shows its current name and price.</summary>
        public void UpdateDish(Dish dish)
        {
            if (Cart.UpdateDish(dish))
                Changed?.Invoke();
        }

        /// <summary>Call after the restaurant deletes a dish, since it can no longer be ordered.</summary>
        public void RemoveDish(string dishId)
        {
            if (Cart.RemoveDish(dishId))
                Changed?.Invoke();
        }

        public void Clear()
        {
            if (Cart.IsEmpty)
                return;

            Cart.Clear();
            Changed?.Invoke();
        }
    }
}
