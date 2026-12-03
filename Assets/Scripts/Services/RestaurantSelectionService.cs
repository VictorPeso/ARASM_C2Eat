using System;
using C2Eat.Domain;

namespace C2Eat.Services
{
    /// <summary>
    /// Remembers which restaurant the user chose, across scene changes.
    /// </summary>
    public sealed class RestaurantSelectionService
    {
        public Restaurant SelectedRestaurant { get; private set; }

        public bool HasSelection => SelectedRestaurant != null;

        public void Select(Restaurant restaurant)
        {
            SelectedRestaurant = restaurant ?? throw new ArgumentNullException(nameof(restaurant));
        }
    }
}
