using System.Collections.Generic;
using UnityEngine;

namespace C2Eat.Data
{
    /// <summary>
    /// Root asset that lists every restaurant available in the app.
    /// </summary>
    [CreateAssetMenu(fileName = "MenuDatabase", menuName = "C2Eat/Menu Database")]
    public sealed class MenuDatabase : ScriptableObject
    {
        [SerializeField] private List<RestaurantDefinition> restaurants = new List<RestaurantDefinition>();

        public IReadOnlyList<RestaurantDefinition> Restaurants => restaurants;

        internal void SetRestaurants(IEnumerable<RestaurantDefinition> definitions)
        {
            restaurants = new List<RestaurantDefinition>(definitions);
        }
    }
}
