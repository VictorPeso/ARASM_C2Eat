using System;
using System.Collections.Generic;
using C2Eat.Domain;

namespace C2Eat.Data
{
    /// <summary>
    /// <see cref="IMenuRepository"/> backed by a local <see cref="MenuDatabase"/> asset.
    /// Invalid data fails fast with a descriptive exception.
    /// </summary>
    public sealed class ScriptableObjectMenuRepository : IMenuRepository
    {
        private readonly MenuDatabase database;
        private IReadOnlyList<Restaurant> restaurants;

        public ScriptableObjectMenuRepository(MenuDatabase database)
        {
            this.database = database != null ? database : throw new ArgumentNullException(nameof(database));
        }

        public IReadOnlyList<Restaurant> GetRestaurants() => restaurants ??= BuildRestaurants();

        private IReadOnlyList<Restaurant> BuildRestaurants()
        {
            var result = new List<Restaurant>();
            var seenIds = new HashSet<string>();

            for (int i = 0; i < database.Restaurants.Count; i++)
            {
                RestaurantDefinition definition = database.Restaurants[i];
                if (definition == null)
                    throw new InvalidOperationException($"{database.name}: restaurant entry {i} is empty.");

                Restaurant restaurant = definition.ToDomain();
                if (!seenIds.Add(restaurant.Id))
                    throw new InvalidOperationException($"{database.name}: duplicate restaurant id '{restaurant.Id}'.");

                result.Add(restaurant);
            }

            return result;
        }
    }
}
