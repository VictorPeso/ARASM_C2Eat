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
    }
}
