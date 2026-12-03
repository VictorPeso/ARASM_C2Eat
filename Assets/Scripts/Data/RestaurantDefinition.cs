using C2Eat.Domain;
using UnityEngine;

namespace C2Eat.Data
{
    /// <summary>
    /// Editable restaurant data stored as a Unity asset.
    /// </summary>
    [CreateAssetMenu(fileName = "Restaurant", menuName = "C2Eat/Restaurant Definition")]
    public sealed class RestaurantDefinition : ScriptableObject
    {
        [Tooltip("Stable unique identifier, e.g. 'eetac-dining-hall'. Do not change once in use.")]
        [SerializeField] private string id;

        [SerializeField] private string displayName;

        public string Id => id;
        public string DisplayName => displayName;

        public Restaurant ToDomain() => new Restaurant(id, displayName);

        internal void Configure(string newId, string newDisplayName)
        {
            id = newId;
            displayName = newDisplayName;
        }
    }
}
