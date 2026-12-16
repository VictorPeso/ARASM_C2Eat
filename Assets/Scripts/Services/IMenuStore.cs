using C2Eat.Domain;

namespace C2Eat.Services
{
    /// <summary>
    /// A menu the restaurant can change. Local today; a shared online menu could implement it later.
    /// </summary>
    public interface IMenuStore : IMenuRepository
    {
        /// <summary>Adds a dish at the end of the menu. It has a generic model until a GLB is uploaded.</summary>
        Dish AddDish(string restaurantId, DishDetails details);

        /// <summary>Replaces a dish's details. Its id, model and place in the menu stay the same.</summary>
        Dish UpdateDish(string restaurantId, string dishId, DishDetails details);

        void RemoveDish(string restaurantId, string dishId);

        /// <summary>True if any original dish was edited or removed.</summary>
        bool HasOriginalDishChanges(string restaurantId);

        /// <summary>Brings back the original dishes as they were. Dishes added by the restaurant are kept.</summary>
        void RestoreOriginalDishes(string restaurantId);
    }
}
