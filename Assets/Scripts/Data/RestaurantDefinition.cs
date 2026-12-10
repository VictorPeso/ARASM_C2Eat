using System.Collections.Generic;
using C2Eat.Domain;
using UnityEngine;

namespace C2Eat.Data
{
    /// <summary>
    /// Editable restaurant data stored as a Unity asset: map position, cuisine and menu.
    /// A restaurant without dishes is shown on the map but cannot be entered.
    /// </summary>
    [CreateAssetMenu(fileName = "Restaurant", menuName = "C2Eat/Restaurant Definition")]
    public sealed class RestaurantDefinition : ScriptableObject
    {
        [Tooltip("Stable unique identifier, e.g. 'eetac-dining-hall'. Do not change once in use.")]
        [SerializeField] private string id;

        [SerializeField] private string displayName;

        [Tooltip("Short cuisine label shown on the map, e.g. 'Italian'.")]
        [SerializeField] private string cuisine;

        [Tooltip("WGS84 decimal degrees, as shown on openstreetmap.org.")]
        [SerializeField] private double latitude;
        [SerializeField] private double longitude;

        [Tooltip("Dishes in menu order. Leave empty for restaurants that are not available yet.")]
        [SerializeField] private List<DishDefinition> dishes = new List<DishDefinition>();

        public string Id => id;
        public string DisplayName => displayName;
        public IReadOnlyList<DishDefinition> Dishes => dishes;

        public Restaurant ToDomain() =>
            new Restaurant(id, displayName, cuisine, new GeoCoordinate(latitude, longitude), dishes.Count > 0);

        internal void Configure(string newId, string newDisplayName, string newCuisine, double newLatitude, double newLongitude)
        {
            id = newId;
            displayName = newDisplayName;
            cuisine = newCuisine;
            latitude = newLatitude;
            longitude = newLongitude;
        }

        internal void SetDishes(IEnumerable<DishDefinition> definitions)
        {
            dishes = new List<DishDefinition>(definitions);
        }
    }
}
