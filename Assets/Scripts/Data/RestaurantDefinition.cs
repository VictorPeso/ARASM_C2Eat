using System.Collections.Generic;
using C2Eat.Domain;
using UnityEngine;

namespace C2Eat.Data
{
    /// <summary>
    /// Editable restaurant data stored as a Unity asset, including its menu.
    /// </summary>
    [CreateAssetMenu(fileName = "Restaurant", menuName = "C2Eat/Restaurant Definition")]
    public sealed class RestaurantDefinition : ScriptableObject
    {
        [Tooltip("Stable unique identifier, e.g. 'eetac-dining-hall'. Do not change once in use.")]
        [SerializeField] private string id;

        [SerializeField] private string displayName;

        [Tooltip("Dishes in menu order.")]
        [SerializeField] private List<DishDefinition> dishes = new List<DishDefinition>();

        public string Id => id;
        public string DisplayName => displayName;
        public IReadOnlyList<DishDefinition> Dishes => dishes;

        public Restaurant ToDomain() => new Restaurant(id, displayName);

        internal void Configure(string newId, string newDisplayName)
        {
            id = newId;
            displayName = newDisplayName;
        }

        internal void SetDishes(IEnumerable<DishDefinition> definitions)
        {
            dishes = new List<DishDefinition>(definitions);
        }
    }
}
