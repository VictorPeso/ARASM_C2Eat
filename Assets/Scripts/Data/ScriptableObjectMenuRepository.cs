using System;
using System.Collections.Generic;
using C2Eat.Domain;

namespace C2Eat.Data
{
    /// <summary>
    /// <see cref="IMenuRepository"/> backed by a local <see cref="MenuDatabase"/> asset.
    /// The whole database is validated on first access; invalid data fails fast with a descriptive exception.
    /// </summary>
    public sealed class ScriptableObjectMenuRepository : IMenuRepository
    {
        private readonly MenuDatabase database;
        private List<Restaurant> restaurants;
        private Dictionary<string, IReadOnlyList<Dish>> dishesByRestaurant;

        public ScriptableObjectMenuRepository(MenuDatabase database)
        {
            this.database = database != null ? database : throw new ArgumentNullException(nameof(database));
        }

        public IReadOnlyList<Restaurant> GetRestaurants()
        {
            EnsureLoaded();
            return restaurants;
        }

        public IReadOnlyList<Dish> GetDishes(string restaurantId)
        {
            EnsureLoaded();
            if (restaurantId == null || !dishesByRestaurant.TryGetValue(restaurantId, out IReadOnlyList<Dish> dishes))
                throw new KeyNotFoundException($"{database.name}: unknown restaurant id '{restaurantId}'.");
            return dishes;
        }

        private void EnsureLoaded()
        {
            if (restaurants != null)
                return;

            var loadedRestaurants = new List<Restaurant>();
            var loadedDishes = new Dictionary<string, IReadOnlyList<Dish>>();

            for (int i = 0; i < database.Restaurants.Count; i++)
            {
                RestaurantDefinition definition = database.Restaurants[i];
                if (definition == null)
                    throw new InvalidOperationException($"{database.name}: restaurant entry {i} is empty.");

                Restaurant restaurant = definition.ToDomain();
                if (loadedDishes.ContainsKey(restaurant.Id))
                    throw new InvalidOperationException($"{database.name}: duplicate restaurant id '{restaurant.Id}'.");

                loadedRestaurants.Add(restaurant);
                loadedDishes.Add(restaurant.Id, BuildDishes(definition, restaurant));
            }

            restaurants = loadedRestaurants;
            dishesByRestaurant = loadedDishes;
        }

        private static IReadOnlyList<Dish> BuildDishes(RestaurantDefinition definition, Restaurant restaurant)
        {
            var dishes = new List<Dish>();
            var seenIds = new HashSet<string>();

            for (int i = 0; i < definition.Dishes.Count; i++)
            {
                DishDefinition dishDefinition = definition.Dishes[i];
                if (dishDefinition == null)
                    throw new InvalidOperationException($"{restaurant}: dish entry {i} is empty.");

                Dish dish = dishDefinition.ToDomain();
                if (!seenIds.Add(dish.Id))
                    throw new InvalidOperationException($"{restaurant}: duplicate dish id '{dish.Id}'.");

                dishes.Add(dish);
            }

            return dishes;
        }
    }
}
