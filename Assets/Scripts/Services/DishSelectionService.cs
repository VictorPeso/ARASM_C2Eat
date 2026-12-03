using System;
using C2Eat.Domain;

namespace C2Eat.Services
{
    /// <summary>
    /// The dish currently shown in AR. Notifies listeners (AR view, UI) when it changes.
    /// </summary>
    public sealed class DishSelectionService
    {
        public Dish SelectedDish { get; private set; }

        public bool HasSelection => SelectedDish != null;

        /// <summary>Raised with the new selection, or null when cleared.</summary>
        public event Action<Dish> SelectionChanged;

        public void Select(Dish dish)
        {
            if (dish == null)
                throw new ArgumentNullException(nameof(dish));
            if (dish == SelectedDish)
                return;

            SelectedDish = dish;
            SelectionChanged?.Invoke(dish);
        }

        public void Clear()
        {
            if (SelectedDish == null)
                return;

            SelectedDish = null;
            SelectionChanged?.Invoke(null);
        }
    }
}
